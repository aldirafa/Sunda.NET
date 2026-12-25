"""Rapikan Kaikki (Wiktionary) dan sundanese.csv (NusaX) ke format kamus Sunda.NET.

Pakai:  python bersihkan_sumber.py <folder Library/Dictionary>

Butuh kedua kamus Balai Bahasa di folder Data sebagai pembanding ejaan é.
Hanya butuh Python standar. Penjelasan field ada di Data/README.md.
Setelah ini jalankan Tools/IsiAksara, karena aksara hasil konverter ikut terhapus.
"""
import collections, csv, json, os, re, sys, unicodedata

POS = {'noun': 'n', 'name': 'n', 'verb': 'v', 'adj': 'a', 'adv': 'adv', 'num': 'num', 'pron': 'pron',
       'proverb': 'peribahasa', 'conj': 'p', 'prep': 'p', 'intj': 'p', 'particle': 'p', 'article': 'p', 'det': 'p'}
REGISTER = {'lemes': 'lemes', 'loma': 'loma', 'cohag': 'kasar', 'kasar': 'kasar'}

# ---------------------------------------------------------------- aksara
LATIN = dict(zip('ᮊᮋᮌᮍᮎᮏᮐᮑᮒᮓᮔᮕᮖᮗᮘᮙᮚᮛᮜᮝᮞᮟᮠᮮᮯ',
                 'k q g ng c j z ny t d n p f v b m y r l w s x h kh sy'.split()))
VOWEL = dict(zip('ᮃᮄᮅᮆᮇᮈᮉ', 'a i u é o e eu'.split()))
SIGN = dict(zip('ᮤᮥᮦᮧᮨᮩ᮪', ['i', 'u', 'é', 'o', 'e', 'eu', '']))
MEDIAL, FINAL = dict(zip('ᮡᮢᮣ', 'yrl')), dict(zip('ᮀᮁᮂ', ['ng', 'r', 'h']))


def is_script(s):
    return any('\u1b80' <= c <= '\u1bbf' for c in s)


def read_script(s):
    """Baca aksara Sunda ke Latin; None kalau ada urutan yang tidak sah."""
    out, i = '', 0
    while i < len(s):
        c = s[i]; i += 1
        if c in LATIN:
            out += LATIN[c]
            if i < len(s) and s[i] in MEDIAL:
                out += MEDIAL[s[i]]; i += 1
            if i < len(s) and s[i] in SIGN:
                out += SIGN[s[i]]; i += 1
            else:
                out += 'a'
        elif c in VOWEL:
            out += VOWEL[c]
        elif c in ' -':
            out += c; continue
        else:
            return None
        if i < len(s) and s[i] in FINAL:
            out += FINAL[s[i]]; i += 1
    return out


def bare(s):
    """Buang beda é/è/ĕ/e, huruf besar, spasi, dan tanda hubung."""
    s = unicodedata.normalize('NFD', s.lower())
    return re.sub(r"[^a-z]", '', s)


# ---------------------------------------------------------------- ejaan é
WORD = re.compile(r"[^\W\d_]+")
AMBIGUOUS_E = re.compile(r'e(?!u)')


def fold(w):
    return re.sub('[éèĕ]', 'e', w.lower())


class Spelling:
    """Menebak é dari kata yang sama di sumber yang menulis é."""

    def __init__(self):
        self.seen = collections.defaultdict(collections.Counter)

    def learn(self, text, weight=1):
        for w in WORD.findall(text.lower()):
            if 'e' in fold(w):
                self.seen[fold(w)][w] += weight

    def word(self, w):
        """-> (ejaan, status): pasti | turunan | ragu | tak-ada"""
        found = self.seen.get(w)
        if found:
            top, n = found.most_common(1)[0]
            return (top, 'pasti') if n >= .8 * sum(found.values()) else (w, 'ragu')
        for suffix in ('keunana', 'keun', 'eun', 'ana', 'na', 'an', ''):
            for prefix in ('', 'dipika', 'mika', 'pika', 'dipang', 'pang', 'nga', 'di', 'ka', 'sa', 'pa'):
                stem = w[len(prefix):len(w) - len(suffix)]
                if (suffix or prefix) and len(stem) > 3 and w == prefix + stem + suffix and stem in self.seen:
                    s, status = self.word(stem)
                    if status == 'pasti':
                        return prefix + s + suffix, 'turunan'
        return w, 'tak-ada'

    def text(self, text):
        states = set()

        def one(m):
            if not AMBIGUOUS_E.search(m[0]):
                return m[0]
            s, state = self.word(m[0]); states.add(state)
            return s
        return WORD.sub(one, text), states


# ---------------------------------------------------------------- umum
def split_gloss(text):
    """Pisah di titik koma; di koma hanya kalau semua bagiannya pendek."""
    def cut(s, sep):
        out, depth = [''], 0
        for c in s:
            depth += (c in '([“') - (c in ')]”')
            if c == sep and depth <= 0: out.append('')
            else: out[-1] += c
        return [p.strip() for p in out if p.strip()]
    result = []
    for part in cut(text, ';'):
        bits = cut(part, ',')
        short = all(len(b.split()) <= 3 and not re.match(r'(or|and|etc|esp|e\.g|usually|as|like)\b', b) for b in bits)
        result += bits if short else [part]
    return [t.rstrip('.') if len(t.split()) <= 3 and not t.endswith('etc.') else t for t in result]


def write(path, items):
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        f.write('[\n' + ',\n'.join(json.dumps(i, ensure_ascii=False) for i in items) + '\n]\n')


def words(items):
    return list(dict.fromkeys(i['word'] for i in items or [] if i.get('word') and not is_script(i['word'])))


# ---------------------------------------------------------------- Kaikki
def kaikki(path, stats):
    raw = [json.loads(line) for line in open(path, encoding='utf-8')]
    latin = [r for r in raw if not is_script(r['word']) and r['pos'] != 'character']
    known = {r['word'] for r in latin}
    extra = collections.defaultdict(list)          # ejaan aksara dari entri "Sundanese spelling of X"
    for r in raw:
        if r['pos'] == 'character':
            stats['huruf/tanda baca aksara dilewati'] += 1
        elif is_script(r['word']):
            gloss = (r['senses'][0].get('glosses') or [''])[0]
            m = re.match(r'Sundanese spelling of ([^(:;]+)', gloss)
            if m and m[1].strip() in known:
                extra[m[1].strip()].append(r['word']); stats['entri ejaan aksara digabung'] += 1
            elif m:
                stats['entri ejaan aksara tanpa pasangan: ' + m[1].strip()] += 1
            else:
                roman = [f['form'] for f in r.get('forms', []) if 'romanization' in f.get('tags', [])]
                word = roman[0] if roman else read_script(r['word'])
                if not word:                       # angka ᮱-᮹
                    stats['angka aksara dilewati'] += 1; continue
                latin.append(dict(r, word=word, script=r['word'])); stats['lema aksara dilatinkan'] += 1

    out = []
    for r in latin:
        head, review = r['word'], set()
        item = {'id': f'wkt-{len(out) + 1:05d}', 'headword': head}
        if r.get('etymology_number'): item['homonym'] = r['etymology_number']
        item['pos'] = POS.get(r['pos'])
        if item['pos'] in (None, 'p') or r['pos'] == 'name': item['posDetail'] = r['pos']

        forms = [r['script']] if 'script' in r else []
        forms += [f['form'].replace('spelling ', '').replace('Script ', '') for f in r.get('forms', []) if is_script(f['form'])]
        good, bad = [], 0
        for a in dict.fromkeys(unicodedata.normalize('NFC', f).strip() for f in forms + extra[head]):
            back = read_script(a)
            if back is not None and bare(back) == bare(head): good.append((a, back))
            else: bad += 1
        stats['ejaan aksara dibuang'] += bad
        if good: item['aksara'] = [a for a, _ in good]
        elif bad: review.add('aksara-rusak')
        if any(re.search('[ᮍᮛᮠ]᮪', a) for a, _ in good): review.add('aksara-tak-baku')

        # é yang tidak ditulis di lema tapi terlihat di aksaranya
        if re.search('[èĕ]', head):
            item['spelling'] = head.replace('è', 'é').replace('ĕu', 'eu').replace('ĕ', 'e')
        elif AMBIGUOUS_E.search(head) and good:
            backs = {b for _, b in good if ' ' not in b and '-' not in b}
            if len(backs) == 1 and ' ' not in head and '-' not in head:
                b = backs.pop()
                if 'é' in b and 'é' not in head: item['spelling'] = b
                elif 'é' in head and b != head.lower(): review.add('é-beda-dengan-aksara')

        ipa = [s['ipa'] for s in r.get('sounds', []) if s.get('ipa')]
        if ipa: item['ipa'] = ipa
        for tag, name in (('active', 'active'), ('passive', 'passive'), ('plural', 'plural'),
                          ('imperative', 'imperative'), ('alternative', 'forms')):
            found = [f['form'] for f in r.get('forms', []) if tag in f.get('tags', []) and not is_script(f['form'])]
            if found: item[name] = list(dict.fromkeys(found))
        if r.get('etymology_text'): item['etymology'] = r['etymology_text']

        item['senses'] = []
        for s in r['senses']:
            glosses = s.get('glosses')
            if not glosses:
                stats['makna kosong dilewati'] += 1; continue
            sense = {'terms': [{'text': t} for t in split_gloss(glosses[-1])]}
            if len(glosses) > 1: sense['group'] = glosses[0].rstrip(':')
            m = re.match(r'\(([^)]*)\)', (s.get('raw_glosses') or [''])[-1])
            shown = re.split(r', ?', m[1]) if m and not glosses[-1].startswith(m[0]) else []
            labels = []
            for tag in dict.fromkeys(shown + s.get('tags', [])):
                k = re.match(r'(?:basa )?(lemes|loma|cohag|kasar)\b(.*)', tag)
                if k:
                    if sense.get('register', REGISTER[k[1]]) != REGISTER[k[1]]: review.add('ragam-ganda')
                    sense['register'] = REGISTER[k[1]]
                    if k[2].strip(): sense['registerNote'] = k[2].strip()
                elif tag not in ('alt-of', 'form-of'): labels.append(tag)
            if labels: sense['labels'] = labels
            ref = [w['word'] for w in s.get('alt_of', []) + s.get('form_of', [])]
            if ref: sense['refersTo'] = ref
            ex = []
            for e in s.get('examples', []):
                x = {'text': e.get('text', '')}
                if e.get('translation') or e.get('english'): x['translation'] = e.get('translation') or e['english']
                if e.get('ref'): x['ref'] = e['ref'].rstrip(':')
                if x['text']: ex.append(x)
            if ex: sense['examples'] = ex
            for key in ('synonyms', 'antonyms'):
                if words(s.get(key)): sense[key] = words(s[key])
            item['senses'].append(sense)
        for key in ('synonyms', 'antonyms', 'derived', 'related'):
            if words(r.get(key)): item[key] = words(r[key])
        if not item['senses']: review.add('tanpa-arti')
        if review: item['review'] = sorted(review)
        out.append(item)
    return out


# ---------------------------------------------------------------- NusaX
def nusax(path, spelling, manual, stats):
    groups = collections.OrderedDict()
    for row in csv.DictReader(open(path, encoding='utf-8')):
        indo, sunda = row['indonesian'].strip(), row['sundanese'].strip()
        if sunda in groups.setdefault(indo, []): stats['pasangan dobel dibuang'] += 1
        else: groups[indo].append(sunda)
    out = []
    for indo, terms in groups.items():
        review, result = set(), []
        for t in terms:
            term = {'text': t}
            if AMBIGUOUS_E.search(t):
                new, states = spelling.text(t)
                if t in manual:                    # koreksi_ejaan.csv menang atas tebakan otomatis
                    term['spelling'], status = manual[t]
                    if status != 'benar':
                        term['spellingGuessed'] = True; review.add('é-ditebak')
                    stats[f'é dari koreksi_ejaan.csv ({status})'] += 1
                elif states & {'ragu', 'tak-ada'}:
                    term['spellingUnknown'] = True; review.add('é-belum-pasti'); stats['é belum pasti'] += 1
                else:
                    term['spelling'] = new
                    if 'turunan' in states: term['spellingInferred'] = True
                    stats['é ' + ('dari kata dasar' if 'turunan' in states else 'dari kata yang sama')] += 1
            result.append(term)
        item = {'id': f'nsx-{len(out) + 1:04d}', 'headword': indo, 'pos': None, 'senses': [{'terms': result}]}
        if review: item['review'] = sorted(review)
        out.append(item)
    return out


def learn_all(data, wiktionary):
    """Kumpulkan bukti ejaan dari kamus yang menulis é."""
    load = lambda f: json.load(open(os.path.join(data, f), encoding='utf-8'))
    sp = Spelling()
    for e in load('kamus-indonesia-sunda.json'):
        for s in e['senses']:
            for t in s['terms']: sp.learn(t['text'])
    for e in load('kamus-ukuran-sunda-indonesia.json'):
        if 'spelling' in e and not e.get('spellingInferred'): sp.learn(e['spelling'], 2)
    for e in wiktionary:
        if any('refersTo' in s for s in e['senses']): continue
        if 'spelling' in e or 'é' in e['headword']: sp.learn(e.get('spelling', e['headword']), 2)
    return sp


def correct_book(path, confirmed, stats):
    """Beri `spelling` pada padanan Balai Bahasa yang e-nya dibetulkan penutur; `text` tetap sesuai buku."""
    entries = json.load(open(path, encoding='utf-8'))
    for e in entries:
        for t in (t for s in e['senses'] for t in s['terms']):
            t.pop('spelling', None)
            new = WORD.sub(lambda m: confirmed.get(m[0], m[0]), t['text'])
            if new != t['text']:
                t['spelling'] = new; stats['padanan Balai Bahasa dibetulkan'] += 1
    write(path, entries)


def correct_wiktionary(entries, corrections):
    """Terapkan koreksi_wiktionary.csv: ejaan, bentuk lain, kelas kata, dan label dari penutur."""
    unused = set(corrections)
    for e in entries:
        c = corrections.get(e['headword'])
        if not c: continue
        unused.discard(e['headword'])
        if c['ejaan'] != e['headword']: e['spelling'] = c['ejaan']
        if c['bentuk_lain']: e['forms'] = list(dict.fromkeys(e.get('forms', []) + c['bentuk_lain'].split('; ')))
        if c['kelas']: e['pos'] = c['kelas']; e.pop('posDetail', None)
        if c['label']:
            for s in e['senses']: s['labels'] = list(dict.fromkeys(s.get('labels', []) + [c['label']]))
    if unused: raise ValueError(f'tidak ada di Wiktionary: {unused}')


def read_corrections(name):
    with open(os.path.join(os.path.dirname(os.path.abspath(__file__)), name), encoding='utf-8-sig') as f:
        return {r['kata']: r for r in csv.DictReader(f)}


def main(folder):
    data, stats = os.path.join(folder, 'Data'), collections.Counter()
    manual = {k: (r['ejaan'], r['status']) for k, r in read_corrections('koreksi_ejaan.csv').items()}
    wkt_corrections = read_corrections('koreksi_wiktionary.csv')
    confirmed = {k: v for k, (v, status) in manual.items() if status == 'benar'}
    wkt = kaikki(os.path.join(folder, 'kaikki.org-dictionary-Sundanese.jsonl'), stats)
    correct_wiktionary(wkt, wkt_corrections)
    spelling = learn_all(data, wkt)
    for old, new in confirmed.items():             # penutur menang atas kamus
        if fold(new) == old: spelling.learn(new, 1000)
    correct_book(os.path.join(data, 'kamus-indonesia-sunda.json'), confirmed, stats)
    for e in wkt:                                  # lema tanpa é yang di kamus lain ditulis é
        if any('refersTo' in s for s in e['senses']) or e['headword'] in wkt_corrections: continue
        if 'é' not in e['headword'] and 'spelling' not in e and AMBIGUOUS_E.search(e['headword']):
            new, states = spelling.text(e['headword'].lower())
            if states == {'pasti'} and 'é' in new:
                e['spellingCandidate'] = ''.join(n.upper() if o.isupper() else n for o, n in zip(e['headword'], new))
                e['review'] = sorted({*e.get('review', []), 'é-beda-dengan-kamus-lain'})
    for e in wkt:                                  # aksaranya akan diisi IsiAksara; e polosnya sudah pasti?
        word = e.get('spelling', e['headword']).lower()
        if wkt_corrections.get(e['headword'], {}).get('status') == 'benar': continue
        if 'aksara' in e or 'spellingCandidate' in e or not AMBIGUOUS_E.search(word): continue
        if any(fold(r) == word for s in e['senses'] for r in s.get('refersTo', [])): continue
        new, states = spelling.text(word)
        ipa = ' '.join(e.get('ipa', []))
        heard = 'ə' in ipa and not re.search('[eɛ]', ipa)
        if not heard and (new != word or states & {'ragu', 'tak-ada'}):
            e['review'] = sorted({*e.get('review', []), 'é-belum-dicek'})
    write(os.path.join(data, 'wiktionary-sunda-inggris.json'), wkt)
    nsx = nusax(os.path.join(folder, 'sundanese.csv'), spelling, manual, stats)
    write(os.path.join(data, 'nusax-indonesia-sunda.json'), nsx)
    for name, items in (('Wiktionary', wkt), ('NusaX', nsx)):
        print(name, len(items), 'entri;', dict(collections.Counter(r for i in items for r in i.get('review', []))))
    for k, n in stats.items(): print(f'  {n:5} {k}')


if __name__ == '__main__':
    sys.stdout.reconfigure(encoding='utf-8')
    main(sys.argv[1])
