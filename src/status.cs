// Claude Code のステータス行から、公式の使用状況（5時間・1週間）を受け取ってファイルに残す。
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
static class St {
  static string Pct(Dictionary<string, object> r, string k) {
    object o; if (!r.TryGetValue(k, out o)) return "-"; Dictionary<string, object> w = o as Dictionary<string, object>; object p;
    return w != null && w.TryGetValue("used_percentage", out p) && p != null ? Math.Round(Convert.ToDouble(p, System.Globalization.CultureInfo.InvariantCulture)) + "%" : "-";
  }
  static int Main() {
    try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }
    try {
      string t = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false)).ReadToEnd(); JavaScriptSerializer j = new JavaScriptSerializer();
      Dictionary<string, object> d = j.Deserialize<Dictionary<string, object>>(t); object o; Dictionary<string, object> r = d.TryGetValue("rate_limits", out o) ? o as Dictionary<string, object> : null;
      if (r == null) { Console.WriteLine("おまかせボタン：使用状況を待っています"); return 0; }
      Dictionary<string, object> w = new Dictionary<string, object>(); w["t"] = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds; w["r"] = r;
      string f = Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location), "usage.json"); File.WriteAllText(f, j.Serialize(w), new UTF8Encoding(false));
      Console.WriteLine("5時間 " + Pct(r, "five_hour") + "  1週間 " + Pct(r, "seven_day"));
    } catch { Console.WriteLine("おまかせボタン"); }
    return 0;
  }
}
