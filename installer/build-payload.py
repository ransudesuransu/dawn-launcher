import os
import sys
import zipfile

src = sys.argv[1]
out = sys.argv[2]
skip_top = {"Game", ".r1xo_game_ready", "gamepack_attach.log", "gamepack_result.txt", "installer_install.log", "installer_silent.log"}
skip_rel = {
    "staging/r1xo.ini",
    "staging/profiles/default.ini",
    "staging/client/r1xo.ini",
}
count = 0
total = 0
with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED, compresslevel=6, allowZip64=True) as z:
    for root, dirs, files in os.walk(src):
        dirs[:] = sorted(d for d in dirs if d not in skip_top and not d.startswith(".gamepack_tmp_"))
        for name in sorted(files):
            if name in skip_top:
                continue
            path = os.path.join(root, name)
            rel = os.path.relpath(path, src).replace("\\", "/")
            if rel in skip_rel:
                continue
            z.write(path, rel)
            count += 1
            total += os.path.getsize(path)
print(f"payload entries={count} bytes={total} output={out}")
