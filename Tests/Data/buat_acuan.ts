// Menjalankan konverter acuan asli (GPL-3.0) dan mencatat hasilnya untuk tes.
//
//   deno run --allow-import=raw.githubusercontent.com --allow-read --allow-write buat_acuan.ts [kata.txt hasil.jsonl]
//
// Tanpa argumen: menulis acuan.jsonl dari teks acak dan contoh di bawah.
// Dengan argumen: memakai tiap baris kata.txt.
import {
  latinToSunda,
  sundaToLatin,
} from "https://raw.githubusercontent.com/aldirafa/Konversi-Aksara-Sunda/991b081ca9d36e19b474ffdbac8942030e12a68a/src/lib/aksara-sunda.ts";

let seed = 2025;
const next = (n: number) => (seed = (seed * 1103515245 + 12345) % 2147483648) % 65536 % n;
const random = (parts: string[], max: number) =>
  Array.from({ length: 1 + next(max) }, () => parts[next(parts.length)]).join("");

const latinParts = [
  ..."aiuoeéaiuoeékgcjztdnpfvbmyrlwsxhqyrl", "eu", "ng", "ny", "kh", "sy", "eu", "ng",
  " ", "-", "'", ".", ",", "|", "1", "20", "7", "e\u0301", "A", "É", "NG", "è", "🙂", "\n",
];
const sundaParts = [
  ...Array.from({ length: 64 }, (_, i) => String.fromCodePoint(0x1b80 + i)),
  ..."ᮊᮌᮒᮔᮞᮤᮥᮦᮧᮨᮩ᮪᮪ᮀᮁᮂᮡᮢᮣ", " ", "|", ".", "a",
];
const examples = [
  "Kang Adang téh kawitna ti wewengkon Tajur.", "Prasasti Batutulis dijieun dina taun 1455 Saka.",
  "karya", "surya", "ragrag", "putra", "keclak", "gebyar", "Al-Qur'an", "150.000", "", "ieu", "strategi",
];

let latin: string[], sunda: string[], out: string;
if (Deno.args.length === 2) {
  latin = Deno.readTextFileSync(Deno.args[0]).split("\n");
  sunda = latin.map(latinToSunda);
  out = Deno.args[1];
} else {
  latin = [...examples, ...Array.from({ length: 1500 }, () => random(latinParts, 12))];
  sunda = Array.from({ length: 1500 }, () => random(sundaParts, 10));
  out = new URL("acuan.jsonl", import.meta.url).pathname.replace(/^\/([A-Z]:)/, "$1");
}
const lines = [
  ...latin.map((s) => ["sunda", s, latinToSunda(s)]),
  ...sunda.map((s) => ["latin", s, sundaToLatin(s)]),
];
Deno.writeTextFileSync(out, lines.map((l) => JSON.stringify(l) + "\n").join(""));
console.log(lines.length, "baris");
