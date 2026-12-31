"""src/ から versions/vN.html と version.json を作る。使い方: python build.py "変更点1" "変更点2" """
import glob, hashlib, json, os, re, sys
rd = lambda p: open(p, encoding="utf-8").read()
src = rd("src/src.html")
html = (src.replace("/*HELPER*/", rd("src/helper.cs")).replace("/*CLI*/", rd("src/cli.cs")).replace("/*STATUS*/", rd("src/status.cs"))
        .replace("/*VIEWER*/", rd("src/viewer.html").replace("</script", "<\\/script")))
v = int(re.search(r"const APP=(\d+);", src).group(1))
zero = "const SUM='" + "0" * 64 + "';"
assert html.count(zero) == 1
html = html.replace(zero, "const SUM='" + hashlib.sha256(html.encode("utf-8")).hexdigest() + "';")
data = html.encode("utf-8")
num = lambda f: int(re.search(r"v(\d+)\.html$", f).group(1))
for old in sorted((f for f in glob.glob("versions/v*.html") if num(f) != v), key=num, reverse=True)[1:]:  # 一番新しいものと1つ前だけ置く
    os.remove(old)
open(f"versions/v{v}.html", "wb").write(data)
json.dump({"v": v, "name": f"Version 1.{v}", "sha256": hashlib.sha256(data).hexdigest(), "notes": sys.argv[1:]},
          open("version.json", "w", encoding="utf-8"), ensure_ascii=False, indent=2)
print("version", v, len(data))
