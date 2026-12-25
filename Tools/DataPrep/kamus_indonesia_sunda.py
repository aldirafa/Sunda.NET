"""Ekstrak "Kamus Indonesia-Sunda-Cerbon" (Balai Bahasa Jabar, 2022) jadi JSON.

Pakai:  python kamus_indonesia_sunda.py <file.pdf> <hasil.json> <gswin64c.exe>

Ghostscript memberi posisi dan jenis huruf tiap karakter. Kolom dipisah dari
posisi x, baris dari posisi y, dan nomor makna dari huruf tebal. Kolom Cerbon
sengaja dibuang. Hanya butuh Python standar dan Ghostscript.
"""
import collections, html, json, re, subprocess, sys, tempfile, os

FIRST, LAST, OFFSET = 20, 412, 19          # halaman PDF; nomor cetak = PDF - 19
POS = r'(?:adv|num|pron|a|n|p|v)'
LABEL = r'(?:cak|Huk|Isl|Sd|Jw|kl|kp)'
SPAN = re.compile(r'<span bbox="[^"]*" font="([^"]*)" size="[\d.]+">(.*?)</span>', re.S)
CHAR = re.compile(r'<char bbox="(-?\d+) (-?\d+) (-?\d+) -?\d+" c="([^"]*)"/>')
SUP = str.maketrans('¹²³', '123')

# Tanda hubung di ujung baris yang cuma pemenggalan, bukan kata ulang.
SPLIT = {('upa-', 'mana'), ('tutuwu-', 'han,'), ('diaco-', 'keun'), ('ngagogo-', 'réng;'),
         ('ku-', 'ku);'), ('cang-', 'kingan'), ('nyerah-', 'keun;'), ('pupu-', 'suhan;'),
         ('nepung-', 'an;'), ('ngaga-', 'sab'), ('gugu-', 'lingan;'), ('mika-', 'nyaah;')}

squash = lambda s: re.sub(r'\s+', ' ', s).strip()
key = lambda s: re.sub('[^a-z]', '', s.split(',')[0].lower().replace('é', 'e'))
AFFIX = re.compile(r'ber|ter|me|pe|ke|se|di|tidak ')


def rows(xml):
    for number, page in enumerate(xml.split('<page>')[1:], FIRST):
        spans = []
        for font, body in SPAN.findall(page):
            chars = [(int(a), int(y), int(b), html.unescape(c)) for a, y, b, c in CHAR.findall(body)]
            if chars and 'Bodoni' not in font and chars[0][1] > 66:
                spans.append((font, chars))
        starts = collections.Counter(next((c[0] for c in ch if c[3].strip()), None) for _, ch in spans)
        starts.pop(None, None)
        mode = lambda lo, hi: max(((k, x) for x, k in starts.items() if lo <= x <= hi), default=(0, None))[1]
        c2, c3 = mode(203, 235), mode(320, 360)
        if not c2 or not c3:
            continue
        lines = []
        for x, y, x2, c, bold in sorted(((c[0], c[1], c[2], c[3], 'Bold' in f) for f, ch in spans for c in ch),
                                        key=lambda c: c[1]):
            if not lines or y - lines[-1][0] > 5:
                lines.append((y, []))
            lines[-1][1].append((x, x2, c, bold))
        found = []
        for _, chars in lines:
            cell, mask, x0, last = ['', ''], ['', ''], None, [None, None]
            for x, x2, c, bold in sorted(chars, key=lambda c: c[0]):
                if x >= c3 - 4:
                    continue
                k = 0 if x < (c2 - 14 if c.isdigit() and bold else c2 - 4) else 1
                if not c.strip():
                    cell[k] += ' '; mask[k] += ' '; continue
                if last[k] is not None and x - last[k] > 2.5 and not cell[k].endswith(' '):
                    cell[k] += ' '; mask[k] += ' '
                if k == 0 and x0 is None:
                    x0 = x
                cell[k] += c; mask[k] += 'b' * len(c) if bold else '.' * len(c); last[k] = x2
            whole = squash(' '.join(cell))
            if whole and not re.fullmatch(r'\d+|[A-Z]|INDONESIA SUNDA', whole) and 'DAFTAR' not in whole:
                found.append((cell, mask, x0))
        base = min((x for _, _, x in found if x is not None), default=0)
        for cell, mask, x0 in found:
            yield number, cell, mask, None if x0 is None else x0 - base


def join(a, b):
    if not a or not b:
        return a or b
    if a.endswith('-') and not a.endswith('--'):
        pair = (re.split(r'[ (;]', a)[-1], b.split(' ')[0])
        return a[:-1] + b if pair in SPLIT else a + b
    return a + ' ' + b


def gather(xml):
    entries = []
    for page, cell, mask, indent in rows(xml):
        head, meaning = squash(cell[0]), squash(cell[1])
        raw = cell[0].rstrip()
        glued = re.search(rf'[a-zé]({POS})$', raw)
        if glued and mask[0][:len(raw)][-len(glued[1]) - 1:] == 'b' + '.' * len(glued[1]):
            head = squash(raw[:-len(glued[1])] + ' ' + glued[1])
        more = False
        if head and entries:
            prev = entries[-1]['head']
            done = re.search(rf' {POS}(?: {LABEL})?[;.]?$', prev)
            more = not re.match(r'[1-9¹²³] ?[a-zA-Z]', head) and bool((re.fullmatch(rf'{POS}(?: {LABEL})?', head) and not done) or prev.endswith(('-', ',', '/'))
                        or (not meaning and not done and not head.startswith(('--', '~'))))
        if head and not more:
            entries.append(dict(head=head, meaning=meaning, page=page, indent=indent))
        elif entries:
            entries[-1]['head'] = join(entries[-1]['head'], head)
            entries[-1]['meaning'] = join(entries[-1]['meaning'], meaning)
    return entries


def split_outside(text, seps):
    out, depth = [''], 0
    for c in text:
        depth += (c == '(') - (c == ')')
        if c in seps and depth <= 0:
            out.append('')
        else:
            out[-1] += c
    return [t for t in map(squash, out) if t]


def senses(text, review):
    text = text.translate(SUP)
    parts, n = [text], 1
    if re.match(r'1 ?\D', text):
        parts, rest = [], text[1:]
        while True:
            n += 1
            m = re.search(rf'(?:^|[ ;]){n} ?(?=[^\d\s;])', rest)
            if not m:
                parts.append(rest); break
            parts.append(rest[:m.start()]); rest = rest[m.end():]
    result = []
    for part in parts:
        terms, after = [], False
        for t in split_outside(re.sub(r', ?(?=\((?:lem|kas)\))', '; ', part), ';'):
            term = {}
            m = re.match(r'\((lem|kas)\b\.? ?([^)]*)\) ?(.*)', t, re.I)
            if m:
                term['register'] = {'lem': 'lemes', 'kas': 'kasar'}[m[1].lower()]
                t, after = m[3] + (f' ({m[2]})' if m[2] else ''), True
            elif after:
                term['registerUncertain'] = True
                review.add('ragam-setelah-label')
            m = re.match(r'(hi|ki) (.+)', t)
            if m:
                term['figurative'] = True; t = m[2]
            m = re.fullmatch(r'(.*?[^( ]) ?\(([^()]*)\)', t)
            if m:
                t, term['note'] = m[1], m[2]
            if ',' in t:
                review.add('koma')
            if re.search(r'\d', t) or t.count('(') != t.count(')') or not t:
                review.add('teks-janggal')
            terms.append({'text': t, **term})
        result.append({'terms': terms})
    if not any(s['terms'] for s in result):
        review.add('tanpa-padanan')
    return result


def build(entries):
    out, lemma, sub = [], None, None
    for i, e in enumerate(entries):
        review, item = set(), {}
        head = e['head'].translate(SUP).rstrip(';.')
        homonym = re.match(r'([1-9]) ?(?=[a-zé])', head, re.I)
        if homonym:
            head = head[homonym.end():]
        said = re.search(r' /([^/]+)/', head)
        if said:
            head = squash(head.replace(said[0], ' '))
        labels = re.findall(rf' ({LABEL})\b', head)
        head = squash(re.sub(rf' {LABEL}\b', '', head))
        m = re.search(rf' ({POS}|m)$', head)
        pos = m[1] if m else None
        if m:
            head = head[:m.start()]
        if pos is None and re.search(r'[a-z]v$', head):   # label menempel: "melunaskanv"
            head, pos = head[:-1], 'v'
        if pos == 'm':
            pos = 'n'; review.add('kelas-m')
        kind = 'compound' if head.startswith(('--', '~')) else 'lemma' if homonym or e['indent'] <= 4 else 'derived'
        if head.startswith('~'):
            head = (sub or lemma or '') + ' ' + head[1:].strip()
        elif head.startswith('--'):
            head = (lemma or '') + ' ' + head[2:].strip()
        forms = [squash(re.sub(rf' {POS}$', '', f)) for f in split_outside(head, ',')]
        forms = [squash(f.replace('--', forms[0])) for f in forms]
        if kind == 'lemma' and lemma and len(key(lemma)) > 3 and AFFIX.match(forms[0]):
            # Turunan yang di buku tercetak rata kiri: memuat lemanya dan melompati urutan abjad.
            later = next((x['head'] for x in entries[i + 1:] if x['indent'] <= 4 and x['head'][0] not in '-~'), '')
            if key(lemma)[1:] in key(forms[0]) and (key(later) < key(forms[0]) or key(forms[0]) < key(lemma)):
                kind = 'derived'
        if kind == 'derived' and lemma and not AFFIX.match(lemma) and not AFFIX.match(forms[0]) \
                and key(forms[0]) > key(lemma) and key(lemma)[1:4] not in key(forms[0]):
            kind = 'lemma'                         # lema yang di buku tercetak menjorok
        if kind == 'lemma':
            if lemma and key(lemma) > key(forms[0]):
                review.add('urutan-abjad')
            lemma, sub = forms[0], None
        elif kind == 'derived':
            sub = forms[0]
        if pos is None and kind != 'compound':
            review.add('tanpa-kelas-kata')
        if any(re.search(r"[^\w' -]|\d", f) for f in forms):
            review.add('lema-janggal')
        item = {'id': f'kis-{len(out) + 1:05d}', 'headword': forms[0], 'type': kind}
        if len(forms) > 1: item['forms'] = forms[1:]
        if kind != 'lemma': item['parent'] = lemma
        if said: item['pronunciation'] = said[1]
        if homonym: item['homonym'] = int(homonym[1])
        item['pos'] = pos
        if labels: item['labels'] = labels
        item['senses'] = senses(e['meaning'], review)
        item['page'] = e['page'] - OFFSET
        if review: item['review'] = sorted(review)
        out.append(item)
    return out


def main(pdf, target, gs):
    with tempfile.TemporaryDirectory() as tmp:
        raw = os.path.join(tmp, 'raw.xml')
        subprocess.run([gs, '-q', '-dNOPAUSE', '-dBATCH', '-sDEVICE=txtwrite', '-dTextFormat=1',
                        f'-dFirstPage={FIRST}', f'-dLastPage={LAST}', f'-sOutputFile={raw}', pdf], check=True)
        with open(raw, encoding='utf-8', errors='replace') as f:
            data = build(gather(f.read()))
    with open(target, 'w', encoding='utf-8', newline='\n') as f:
        f.write('[\n' + ',\n'.join(json.dumps(d, ensure_ascii=False) for d in data) + '\n]\n')
    print(len(data), 'entri;', collections.Counter(d['type'] for d in data))
    print('perlu dicek:', collections.Counter(r for d in data for r in d.get('review', [])))


if __name__ == '__main__':
    main(*sys.argv[1:4])
