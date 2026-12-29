"""src/ から versions/vN.html と version.json を作る。使い方: python build.py "変更点1" "変更点2" """
import hashlib, json, re, sys
src = open("src/src.html", encoding="utf-8").read()
html = src.replace("/*HELPER*/", open("src/helper.cs", encoding="utf-8").read())
v = int(re.search(r"const APP=(\d+);", src).group(1))
data = html.encode("utf-8")
open(f"versions/v{v}.html", "wb").write(data)
json.dump({"v": v, "sha256": hashlib.sha256(data).hexdigest(), "notes": sys.argv[1:]},
          open("version.json", "w", encoding="utf-8"), ensure_ascii=False, indent=2)
print("version", v)
