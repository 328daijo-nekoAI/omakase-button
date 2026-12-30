// omakase コマンド。頼みを受け渡し用フォルダに置き、アプリの返事を画面に出す。
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;

static class Cli {
  static string dir;
  static readonly JavaScriptSerializer J = new JavaScriptSerializer();
  static void Put(string name, object o) {
    string t = Path.Combine(dir, name + ".tmp"), f = Path.Combine(dir, name);
    File.WriteAllText(t, J.Serialize(o), new UTF8Encoding(false)); if (File.Exists(f)) File.Delete(f); File.Move(t, f);
  }
  static int Main(string[] a) {
    try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }
    if (a.Length == 0 || a[0] == "help" || a[0] == "--help") {
      Console.WriteLine("使い方:\n  omakase \"メモ帳を開いて買い物リストを書いて\"\n  omakase /流れの名前 入力\n  omakase /一覧 | /使用状況 | /止める | /更新\n\nおまかせボタンを起動し、設定の「コマンド（CLI）を使う」をオンにしておきます。");
      return 0;
    }
    dir = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "cli");
    if (!File.Exists(Path.Combine(dir, "on"))) { Console.Error.WriteLine("設定の「コマンド（CLI）を使う」がオフか、アプリが起動していません。"); return 2; }
    string id = Guid.NewGuid().ToString("N").Substring(0, 12), outf = Path.Combine(dir, id + ".out.json");
    Dictionary<string, object> q = new Dictionary<string, object>(); q["id"] = id; q["text"] = string.Join(" ", a); Put(id + ".in.json", q);
    int shown = 0, wait = 0; string asked = "";
    while (true) {
      Thread.Sleep(400);
      Dictionary<string, object> r = null;
      try { if (File.Exists(outf)) r = J.Deserialize<Dictionary<string, object>>(File.ReadAllText(outf, Encoding.UTF8)); } catch { }
      if (r == null) { if (++wait > 50) { Console.Error.WriteLine("アプリから返事がありません。起動しているか確かめてください。"); try { File.Delete(Path.Combine(dir, id + ".in.json")); } catch { } return 3; } continue; }
      wait = 0;
      List<string> lines = new List<string>(); object o;
      if (r.TryGetValue("lines", out o) && o is IEnumerable) foreach (object x in (IEnumerable)o) lines.Add(x == null ? "" : x.ToString());
      for (; shown < lines.Count; shown++) Console.WriteLine(lines[shown]);
      string ask = r.TryGetValue("ask", out o) && o != null ? o.ToString() : "", askId = r.TryGetValue("askId", out o) && o != null ? o.ToString() : "";
      if (ask.Length > 0 && askId != asked) {
        asked = askId; Console.Write(ask + " [y/N] "); string y = Console.ReadLine();
        Dictionary<string, object> w = new Dictionary<string, object>(); w["askId"] = askId; w["yes"] = y != null && y.Trim().ToLowerInvariant() == "y"; Put(id + ".ans.json", w);
      }
      if (r.TryGetValue("done", out o) && o is bool && (bool)o) { try { File.Delete(outf); } catch { } return r.TryGetValue("ok", out o) && o is bool && (bool)o ? 0 : 1; }
    }
  }
}
