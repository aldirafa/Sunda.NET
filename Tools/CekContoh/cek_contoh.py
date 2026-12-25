"""Menjalankan semua contoh kode VB dan C# di dokumentasi memakai paket NuGet yang sudah jadi.

Pakai: python Tools/CekContoh/cek_contoh.py artifacts/Sunda.NET.0.1.0.nupkg [--tulis]

Tiap blok ```vb dan ```csharp dijalankan sendiri-sendiri. Kalau blok ```text ada tepat sesudahnya, isinya harus sama
dengan yang dicetak contoh itu. --tulis mengisi blok ```text dengan hasil sebenarnya; baca lagi hasilnya sebelum disimpan.

Contohnya dipasang di project library, lalu dijalankan dari project lain. Jadi sekalian dites bahwa data kamus ikut
terbawa ke aplikasi yang memakai Sunda.NET secara tidak langsung.
"""
import pathlib
import re
import subprocess
import sys
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[2]
DOCS = [ROOT / "README.md", ROOT / "README.en.md", ROOT / "docs/nuget-readme.md", *sorted((ROOT / "docs/wiki").glob("*.md"))]
BLOCK = re.compile(r"```(vb|csharp)\n(.*?)```(?:\n\n```text\n(.*?)```)?", re.S)
MARK = "@@contoh "

PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <RestorePackagesPath>../paket</RestorePackagesPath>
    <RootNamespace></RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    {extra}
  </PropertyGroup>
  <ItemGroup>{items}</ItemGroup>
</Project>"""
REFERENCE = '<PackageReference Include="Sunda.NET" Version="{version}" />'


def wrap(language, number, code):
    keyword = "Imports " if language == "vb" else "using "
    lines = code.splitlines()
    imports = "\n".join(l for l in lines if l.startswith(keyword) and "=" not in l)
    body = "\n".join(l for l in lines if not (l.startswith(keyword) and "=" not in l))
    if language == "vb":
        return f"Option Strict On\n{imports}\nPublic Module Contoh{number}\nPublic Sub Run()\n{body}\nEnd Sub\nEnd Module\n"
    return f"{imports}\npublic static class Contoh{number}\n{{\npublic static void Run()\n{{\n{body}\n}}\n}}\n"


def main():
    write = "--tulis" in sys.argv
    package = pathlib.Path(next(a for a in sys.argv[1:] if not a.startswith("--"))).resolve()
    version = package.name.removeprefix("Sunda.NET.").removesuffix(".nupkg")
    texts = {path: path.read_text(encoding="utf-8") for path in DOCS}
    examples = [(path, match) for path, text in texts.items() for match in BLOCK.finditer(text)]

    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as folder:
        folder = pathlib.Path(folder)
        for language, extension in (("vb", "vb"), ("csharp", "cs")):
            project = folder / language
            project.mkdir()
            (project / f"{language}.{extension}proj").write_text(
                PROJECT.format(extra="", items=REFERENCE.format(version=version)), encoding="utf-8")
            for number, (_, match) in enumerate(examples):
                if match[1] == language:
                    (project / f"Contoh{number}.{extension}").write_text(wrap(language, number, match[2]), encoding="utf-8")
        app = folder / "app"
        app.mkdir()
        (app / "app.csproj").write_text(PROJECT.format(
            extra="<OutputType>Exe</OutputType>",
            items='<ProjectReference Include="../vb/vb.vbproj" /><ProjectReference Include="../csharp/csharp.csproj" />'), encoding="utf-8")
        calls = "".join(f'Console.WriteLine("{MARK}{n}"); Contoh{n}.Run();\n' for n in range(len(examples)))
        (app / "Program.cs").write_text("Console.OutputEncoding = new System.Text.UTF8Encoding(false);\n" + calls, encoding="utf-8")
        (folder / "nuget.config").write_text(
            f'<configuration><packageSources><clear /><add key="lokal" value="{package.parent}" /></packageSources></configuration>', encoding="utf-8")

        result = subprocess.run(["dotnet", "run", "--project", str(app)], cwd=folder, capture_output=True, text=True, encoding="utf-8")
    if result.returncode:
        sys.exit(f"Contoh gagal dibangun atau dijalankan:\n{result.stdout}\n{result.stderr}")

    outputs = [part.partition("\n")[2].strip() for part in result.stdout.split(MARK)[1:]]
    failures = 0
    for (path, match), output in reversed(list(zip(examples, outputs, strict=True))):
        if match[3] is None or match[3].strip() == output:
            continue
        if write:
            texts[path] = texts[path][:match.start(3)] + output + "\n" + texts[path][match.end(3):]
        else:
            failures += 1
            line = texts[path][:match.start()].count("\n") + 1
            print(f"{path.relative_to(ROOT)}:{line}: hasilnya beda.\n--- di dokumen\n{match[3].strip()}\n--- sebenarnya\n{output}\n")
    if write:
        for path, text in texts.items():
            path.write_text(text, encoding="utf-8", newline="\n")
    checked = sum(match[3] is not None for _, match in examples)
    print(f"{len(examples)} contoh jalan, {checked} dibandingkan hasilnya, {failures} beda.")
    sys.exit(1 if failures else 0)


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    main()
