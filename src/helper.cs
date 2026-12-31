// おまかせボタンの「手」。標準入力から1行1JSONの命令を受け、標準出力に1行1JSONで返す。
// Windows 標準の csc.exe (C# 5) でコンパイルできる書き方にしてある。
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Automation;
using System.Windows.Forms;

class Overlay : Form {
  public Rectangle Region0; public Point Cur; public bool ShowCur; public string Note = "";
  static readonly Color Key = Color.FromArgb(1, 2, 3);
  public Overlay() {
    FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true;
    StartPosition = FormStartPosition.Manual; BackColor = Key; TransparencyKey = Key; DoubleBuffered = true;
    AutoScaleMode = AutoScaleMode.None;
  }
  protected override bool ShowWithoutActivation { get { return true; } }
  protected override CreateParams CreateParams { get {
    CreateParams c = base.CreateParams; c.ExStyle |= 0x20 | 0x80000 | 0x8000000 | 0x80; return c; } }
  protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); N.SetWindowDisplayAffinity(Handle, 0x11); }
  protected override void OnPaint(PaintEventArgs e) {
    Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.None;
    Color c = Color.FromArgb(233, 78, 40);
    using (Pen p = new Pen(c, 4)) g.DrawRectangle(p, 2, 2, Width - 5, Height - 5);
    if (!ShowCur) return;
    int x = Cur.X - Left, y = Cur.Y - Top;
    Point[] a = { new Point(x, y), new Point(x, y + 30), new Point(x + 8, y + 23), new Point(x + 14, y + 35),
      new Point(x + 20, y + 32), new Point(x + 14, y + 20), new Point(x + 24, y + 20) };
    using (Brush b = new SolidBrush(c)) g.FillPolygon(b, a);
    using (Pen w = new Pen(Color.White, 2)) g.DrawPolygon(w, a);
  }
}

static class N {
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
  [StructLayout(LayoutKind.Sequential)] public struct GUI { public int cb, flags; public IntPtr act, focus, cap, menu, move, caret; public RECT rc; }
  public delegate bool EnumCb(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr v);
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool SetWindowDisplayAffinity(IntPtr h, uint a);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumCb cb, IntPtr l);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] public static extern bool IsZoomed(IntPtr h);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(Point p);
  [DllImport("user32.dll")] public static extern IntPtr RealChildWindowFromPoint(IntPtr h, Point p);
  [DllImport("user32.dll")] public static extern IntPtr GetLastActivePopup(IntPtr h);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint f);
  [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint f);
  [DllImport("user32.dll")] public static extern bool ScreenToClient(IntPtr h, ref Point p);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
  [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern int SetWindowRgn(IntPtr h, IntPtr r, bool redraw);
  [DllImport("gdi32.dll")] public static extern IntPtr CreateRectRgn(int a, int b, int c, int d);
  [DllImport("gdi32.dll")] public static extern IntPtr CreateRoundRectRgn(int a, int b, int c, int d, int w, int h);
  [DllImport("gdi32.dll")] public static extern int CombineRgn(IntPtr o, IntPtr a, IntPtr b, int mode);
  [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int t, uint f);
  [StructLayout(LayoutKind.Sequential)] public struct PLACE { public int len, flags, show; public Point min, max; public RECT rc; }
  [DllImport("user32.dll")] public static extern bool GetWindowPlacement(IntPtr h, ref PLACE p);
  [DllImport("user32.dll")] public static extern bool SetWindowPlacement(IntPtr h, ref PLACE p);
  [StructLayout(LayoutKind.Sequential)] public struct LASTIN { public uint cb, time; }
  [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref LASTIN l);
  [DllImport("user32.dll")] public static extern bool AttachThreadInput(uint a, uint b, bool on);
  [DllImport("kernel32.dll")] public static extern uint GetCurrentThreadId();
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern bool GetGUIThreadInfo(uint t, ref GUI g);
  [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint c, uint t);
  [DllImport("user32.dll")] public static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, int x, int y, int d, UIntPtr e);
  [DllImport("user32.dll")] public static extern bool GetCursorPos(out Point p);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [StructLayout(LayoutKind.Sequential)] public struct KEYB { public ushort vk, scan; public uint flags, time; public IntPtr extra; }
  [StructLayout(LayoutKind.Sequential)] public struct MOUSE { public int dx, dy, data; public uint flags, time; public IntPtr extra; }
  [StructLayout(LayoutKind.Explicit)] public struct UNI { [FieldOffset(0)] public KEYB k; [FieldOffset(0)] public MOUSE m; }
  [StructLayout(LayoutKind.Sequential)] public struct INPUT { public uint type; public UNI u; }
  [DllImport("user32.dll")] public static extern uint SendInput(uint n, INPUT[] i, int size);
  public static void Uni(char c) {
    INPUT[] a = new INPUT[2];
    for (int i = 0; i < 2; i++) { a[i].type = 1; a[i].u.k.scan = c; a[i].u.k.flags = i == 0 ? 4u : 6u; }
    SendInput(2, a, Marshal.SizeOf(typeof(INPUT)));
  }
  [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int n);
}

class Item { public AutomationElement El; public IntPtr Root; public Point C; public string Name, Role; public bool Pw; }

static class Program {
  static readonly JavaScriptSerializer J = new JavaScriptSerializer();
  static Overlay ov; static Rectangle region, view; static bool back; static IntPtr aim = IntPtr.Zero; static string[] deny = new string[0]; static double scale = 1; static bool real;
  static List<Item> items = new List<Item>();
  static IntPtr lastRoot = IntPtr.Zero, lastWnd = IntPtr.Zero;
  static readonly string[] Block = { "claude", "consent", "credentialuibroker", "lockapp", "logonui", "sechealthui", "1password", "bitwarden", "keepass", "lastpass" };

  [MTAThread] static int Main(string[] args) {
    if (args.Length > 0 && args[0] == "share") { try { N.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { } J.MaxJsonLength = int.MaxValue; ovh = new IntPtr(-1); return Share.Run(); }
    if (args.Length > 0 && args[0] == "net") { J.MaxJsonLength = int.MaxValue; return Fetch(); }
    if (args.Length > 0 && args[0] == "screen") { try { N.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { } J.MaxJsonLength = int.MaxValue; ovh = new IntPtr(-1); return Watch(); }
    if (args.Length > 0 && args[0] == "auth") { J.MaxJsonLength = int.MaxValue; return Auth.Run(); }
    try { if (!N.SetProcessDpiAwarenessContext(new IntPtr(-4))) N.SetProcessDPIAware(); } catch { N.SetProcessDPIAware(); }
    J.MaxJsonLength = int.MaxValue;
    region = view = Screen.PrimaryScreen.WorkingArea;
    ManualResetEvent ready = new ManualResetEvent(false);
    Thread t = new Thread(delegate() { ov = new Overlay(); IntPtr h = ov.Handle; ready.Set(); Application.Run(); });
    t.SetApartmentState(ApartmentState.STA); t.IsBackground = true; t.Start(); ready.WaitOne();
    StreamReader r = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false));
    string line;
    while ((line = r.ReadLine()) != null) {
      if (line.Trim().Length == 0) continue;
      object id = null; Dictionary<string, object> res = new Dictionary<string, object>();
      try {
        Dictionary<string, object> m = J.Deserialize<Dictionary<string, object>>(line);
        m.TryGetValue("id", out id);
        Do(S(m, "cmd"), m, res); res["ok"] = true;
      } catch (Exception e) { res["ok"] = false; res["error"] = e.Message; }
      res["id"] = id; Send(res);
    }
    return 0;
  }

  static void Send(object o) {
    string s = J.Serialize(o); StringBuilder b = new StringBuilder(s.Length + 64);
    foreach (char c in s) { if (c < 128) b.Append(c); else b.Append("\\u").Append(((int)c).ToString("x4")); }
    byte[] d = Encoding.ASCII.GetBytes(b.Append('\n').ToString());
    Stream o1 = Console.OpenStandardOutput(); o1.Write(d, 0, d.Length); o1.Flush();
  }
  static string S(Dictionary<string, object> m, string k) { object v; return m.TryGetValue(k, out v) && v != null ? v.ToString() : ""; }
  static bool B(Dictionary<string, object> m, string k) { object v; return m.TryGetValue(k, out v) && v is bool && (bool)v; }
  static bool Has(Dictionary<string, object> m, string k) { object v; return m.TryGetValue(k, out v) && v != null; }
  static double D(Dictionary<string, object> m, string k) { return Convert.ToDouble(m[k], System.Globalization.CultureInfo.InvariantCulture); }
  static Exception No(string s) { return new InvalidOperationException(s); }

  // 利用者が使っている窓（キーボードの行き先）を、作業の前後で変えない
  static readonly byte[] Salt = Encoding.UTF8.GetBytes("OmakaseButton");
  static readonly string[] Quiet = { "open", "bring", "click", "type", "key", "scroll", "chrome", "tile" };
  static void Do(string cmd, Dictionary<string, object> m, Dictionary<string, object> res) {
    bool guard = Array.IndexOf(Quiet, cmd) >= 0 && !B(m, "steal"); bool isReal = B(m, "real") && real;
    if (guard && isReal) WaitIdle();
    IntPtr mine = N.GetForegroundWindow();
    try { Do1(cmd, m, res); }
    finally { if (guard && mine != IntPtr.Zero) { for (int i = 0; i < (isReal ? 1 : 5); i++) { Thread.Sleep(80); if (GiveBack(mine)) res["gaveback"] = true; } } }
  }
  static bool GiveBack(IntPtr mine) {
    IntPtr now = N.GetForegroundWindow();
    if (now == mine || !N.IsWindowVisible(mine) || N.IsIconic(mine)) return false;
    // 利用者が自分で別の窓へ移ったのなら、じゃまをしない
    IntPtr top = N.GetAncestor(now, 2); if (now != IntPtr.Zero && top != lastRoot && top != aim && N.GetLastActivePopup(lastRoot) != top) return false;
    uint pid, a = N.GetWindowThreadProcessId(now, out pid), me = N.GetCurrentThreadId();
    bool at = a != 0 && a != me && N.AttachThreadInput(me, a, true);
    try { return N.SetForegroundWindow(mine); } finally { if (at) N.AttachThreadInput(me, a, false); }
  }
  static void WaitIdle() { // 本物を借りるのは、利用者の手が1.5秒止まってから
    for (int i = 0; i < 100; i++) {
      N.LASTIN l = new N.LASTIN(); l.cb = 8; if (!N.GetLastInputInfo(ref l) || unchecked((uint)Environment.TickCount - l.time) > 1500) return;
      Thread.Sleep(200);
    }
    throw No("あなたが入力中なので、本物のマウスとキーボードは借りませんでした");
  }
  static void Do1(string cmd, Dictionary<string, object> m, Dictionary<string, object> res) {
    switch (cmd) {
      case "region": SetRegion(S(m, "side"), S(m, "display"), B(m, "show")); back = S(m, "mode") == "back"; aim = IntPtr.Zero; lastRoot = lastWnd = IntPtr.Zero; real = B(m, "real") && !back; Deny(m); break;
      case "displays": Displays(res); break;
      case "hide": Ui(delegate { ov.Hide(); }); break;
      case "look": Look(res); break;
      case "click": Click(m, res); break;
      case "type": TypeText(m, res); break;
      case "key": Key(m, res); break;
      case "scroll": Scroll(m); break;
      case "open": Open(S(m, "target"), res); break;
      case "bring": Bring(S(m, "title"), res); break;
      case "tile": Tile(S(m, "layout"), S(m, "side"), S(m, "display"), res); break;
      case "untile": Untile(res); break;
      case "chrome": Chrome(res); break;
      case "seal": res["data"] = Convert.ToBase64String(System.Security.Cryptography.ProtectedData.Protect(Encoding.UTF8.GetBytes(S(m, "text")), Salt, System.Security.Cryptography.DataProtectionScope.CurrentUser)); break;
      case "unseal": res["text"] = Encoding.UTF8.GetString(System.Security.Cryptography.ProtectedData.Unprotect(Convert.FromBase64String(S(m, "data")), Salt, System.Security.Cryptography.DataProtectionScope.CurrentUser)); break;
      case "quit": Me(S(m, "size")); Quit(S(m, "how"), res); break;
      case "claude": Process.Start("claude://claude.ai/new?q=" + Uri.EscapeDataString(S(m, "q"))); break;
      case "pin": res["done"] = Me(S(m, "size")) != IntPtr.Zero; Undo(); Pin(S(m, "on") == "1"); break;
      case "shape": Me(S(m, "w") + "," + S(m, "h")); Shape(S(m, "w"), S(m, "h"), S(m, "r"), res); break;
      case "clip": res["text"] = Clip(); break;
      case "photo": { Rectangle pa; noCur = true; try { byte[] j = null; int[] ws = { 1280, 1280, 1024, 800 }; long[] qs = { 75L, 50L, 45L, 35L };
        for (int i = 0; i < ws.Length; i++) { j = Snap(S(m, "display"), out pa, ws[i], qs[i]); if (j.Length <= 170000) break; } if (j.Length > 170000) throw No("画面が大きすぎて送れませんでした");
        res["d"] = Convert.ToBase64String(j); if (B(m, "full")) res["f"] = Convert.ToBase64String(Snap(S(m, "display"), out pa, 100000, 88L)); } finally { noCur = false; } break; }
      case "media": Media(S(m, "key")); break;
      case "voice": Tap(0x5B, 0x48); break;
      default: throw No("unknown command");
    }
  }
  static void Ui(MethodInvoker f) { ov.Invoke(f); }

  static void Displays(Dictionary<string, object> res) {
    List<object> l = new List<object>();
    foreach (Screen c in Screen.AllScreens) { Dictionary<string, object> o = new Dictionary<string, object>();
      o["name"] = c.DeviceName; o["main"] = c.Primary; o["w"] = c.Bounds.Width; o["h"] = c.Bounds.Height; o["x"] = c.Bounds.X; l.Add(o); }
    res["displays"] = l;
  }
  static void Deny(Dictionary<string, object> m) {
    List<string> l = new List<string>(); object v;
    if (m.TryGetValue("deny", out v) && v is System.Collections.IEnumerable && !(v is string))
      foreach (object o in (System.Collections.IEnumerable)v) if (o != null && o.ToString().Trim().Length > 0) l.Add(o.ToString().Trim());
    deny = l.ToArray();
  }
  static Screen AreaOf(string display) {
    if (display.Length == 0) return Screen.PrimaryScreen;
    foreach (Screen q in Screen.AllScreens) if (q.DeviceName == display) return q;
    throw No("選んだ画面がつながっていません。画面を選び直してください");
  }
  // 画面を分ける。元の位置を覚えておき、いつでも戻せるようにする
  static List<KeyValuePair<IntPtr, N.PLACE>> undo = new List<KeyValuePair<IntPtr, N.PLACE>>();
  static List<IntPtr> Users() {
    List<IntPtr> l = new List<IntPtr>();
    foreach (IntPtr h in Tops()) { Rectangle r = Rect(h); if (r.Width > 120 && r.Height > 80 && Title(h).IndexOf("おまかせボタン", StringComparison.Ordinal) < 0) l.Add(h); }
    return l;
  }
  static void Keep(IntPtr h) { N.PLACE p = new N.PLACE(); p.len = Marshal.SizeOf(typeof(N.PLACE)); if (N.GetWindowPlacement(h, ref p)) undo.Add(new KeyValuePair<IntPtr, N.PLACE>(h, p)); }
  static void Tile(string layout, string side, string display, Dictionary<string, object> res) {
    Rectangle a = AreaOf(display).WorkingArea; List<IntPtr> w = Users(); List<Rectangle> r = new List<Rectangle>();
    int hw = a.Width / 2, hh = a.Height / 2, tw = a.Width / 3;
    Rectangle L1 = new Rectangle(a.X, a.Y, hw, a.Height), R1 = new Rectangle(a.X + hw, a.Y, a.Width - hw, a.Height);
    if (layout == "me") r.Add(side == "left" ? R1 : L1);
    else if (layout == "two") { r.Add(L1); r.Add(R1); }
    else if (layout == "rows") { r.Add(new Rectangle(a.X, a.Y, a.Width, hh)); r.Add(new Rectangle(a.X, a.Y + hh, a.Width, a.Height - hh)); }
    else if (layout == "three") for (int i = 0; i < 3; i++) r.Add(new Rectangle(a.X + tw * i, a.Y, i == 2 ? a.Width - tw * 2 : tw, a.Height));
    else if (layout == "four") for (int i = 0; i < 4; i++) r.Add(new Rectangle(a.X + hw * (i % 2), a.Y + hh * (i / 2), i % 2 == 1 ? a.Width - hw : hw, i / 2 == 1 ? a.Height - hh : hh));
    else if (layout == "desktop") { undo.Clear(); foreach (IntPtr h in w) { Keep(h); N.ShowWindow(h, 6); } res["count"] = w.Count; return; }
    else throw No("unknown layout");
    if (w.Count == 0) throw No("並べる窓がありません");
    undo.Clear(); int n = Math.Min(w.Count, r.Count);
    for (int i = 0; i < n; i++) {
      Keep(w[i]); if (N.IsZoomed(w[i])) { N.ShowWindow(w[i], 4); Thread.Sleep(80); }
      for (int k = 0; k < 2; k++) N.SetWindowPos(w[i], IntPtr.Zero, r[i].X, r[i].Y, r[i].Width, r[i].Height, 0x14);
    }
    res["count"] = n;
  }
  static void Untile(Dictionary<string, object> res) {
    if (undo.Count == 0) throw No("元にもどす並びがありません");
    for (int i = undo.Count - 1; i >= 0; i--) { N.PLACE p = undo[i].Value; if (N.IsWindowVisible(undo[i].Key)) N.SetWindowPlacement(undo[i].Key, ref p); }
    res["count"] = undo.Count; undo.Clear();
  }
  static void Chrome(Dictionary<string, object> res) {
    foreach (IntPtr h in Tops()) if (Proc(h).ToLowerInvariant() == "chrome" && !Blocked(h)) { Fit(h, false); res["window"] = Title(h); return; }
    HashSet<IntPtr> before = new HashSet<IntPtr>(Tops()); IntPtr prev = N.GetForegroundWindow();
    try { Process.Start("chrome.exe", "--new-window \"https://www.google.com/\""); } catch { throw No("Chromeが見つかりません"); }
    WaitNew(before, prev, res);
  }
  // このアプリ自身の窓だけを閉じる
  static IntPtr me; // この「おまかせボタン」の窓。Claude本体でこのページを開くと題名が似るので、題名だけでなく大きさも合うものを1つだけ選ぶ
  static bool Named(IntPtr h) { string t = Title(h); if (t != "おまかせボタン" && t != "おまかせボタン (Artifact)") return false; string p = Proc(h).ToLowerInvariant();
    return !(p == "explorer" || p == "chrome" || p == "msedge" || p == "firefox" || p == "brave" || p.Length == 0);
  }
  static IntPtr Me(string size) {
    if (me != IntPtr.Zero && N.IsWindow(me)) return me; me = IntPtr.Zero; string[] v = size.Split(','); double w, t; if (v.Length != 2 || !double.TryParse(v[0], out w) || !double.TryParse(v[1], out t) || w < 20) return me;
    N.EnumWindows(delegate(IntPtr h, IntPtr x) { if (!N.IsWindowVisible(h) || !Named(h)) return true; Rectangle a = Rect(h); double k = a.Width / w; if (k < 0.9 || k > 5 || Math.Abs(a.Height - t * k) > 5 * k) return true; me = h; return false; }, IntPtr.Zero); return me;
  }
  static bool Mine(IntPtr h) { return h == me && me != IntPtr.Zero; }
  static void Undo() { // 前のVersionが、Claude本体の窓まで一番上に固定していたのを元にもどす
    N.EnumWindows(delegate(IntPtr h, IntPtr x) { if (h != me && Title(h).StartsWith("おまかせボタン", StringComparison.Ordinal) && Proc(h).ToLowerInvariant().Contains("claude") && (N.GetWindowLong(h, -20) & 8) != 0) N.SetWindowPos(h, new IntPtr(-2), 0, 0, 0, 0, 0x13); return true; }, IntPtr.Zero);
  }
  static volatile bool pin; static Thread pinT;
  static void Pin(bool on) { // ほかの窓（Claude本体も）を押しても、この窓を手前に置き続ける
    pin = on; if (!on || pinT != null) return;
    pinT = new Thread(delegate() { List<IntPtr> w = new List<IntPtr>(); IntPtr last = IntPtr.Zero; int n = 0, back = 0;
      while (true) { Thread.Sleep(250); if (!pin) { last = IntPtr.Zero; continue; } try {
        IntPtr f = N.GetForegroundWindow(); bool moved = f != last; last = f;
        if (moved || n++ % 8 == 0) { List<IntPtr> x = new List<IntPtr>(); N.EnumWindows(delegate(IntPtr h, IntPtr p) { if (N.IsWindowVisible(h) && Mine(h)) x.Add(h); return true; }, IntPtr.Zero); w = x; }
        if (n % 80 == 0) back = 0;
        foreach (IntPtr h in w) { if (!pin || !N.IsWindowVisible(h)) continue;
          if (N.IsIconic(h)) { if (back++ < 6) N.ShowWindow(h, 4); else continue; }
          if ((moved && f != h) || (N.GetWindowLong(h, -20) & 8) == 0) N.SetWindowPos(h, new IntPtr(-1), 0, 0, 0, 0, 0x13); } } catch { } } });
    pinT.IsBackground = true; pinT.Start();
  }
  static void Shape(string w, string h, string r, Dictionary<string, object> res) { // 見えている形に窓を切りぬく。すき間は後ろの窓が見えて、押せる
    IntPtr win = me != IntPtr.Zero && N.IsWindow(me) && N.IsWindowVisible(me) && !N.IsIconic(me) ? me : IntPtr.Zero;
    if (win == IntPtr.Zero) { res["done"] = false; return; }
    if (r.Length == 0) { res["done"] = N.SetWindowRgn(win, IntPtr.Zero, true) != 0; return; }
    Rectangle a = Rect(win); double dw = double.Parse(w), dh = double.Parse(h), k = a.Width / dw;
    if (k < 0.5 || Math.Abs(a.Height - dh * k) > 4 * k) { res["done"] = false; res["stale"] = true; return; } // 大きさがまだ変わりきっていない
    IntPtr all = N.CreateRectRgn(0, 0, 0, 0);
    foreach (string one in r.Split(';')) { string[] v = one.Split(','); double[] d = new double[5]; for (int i = 0; i < 5; i++) d[i] = double.Parse(v[i]) * k;
      IntPtr g = N.CreateRoundRectRgn((int)Math.Floor(d[0]), (int)Math.Floor(d[1]), (int)Math.Ceiling(d[0] + d[2]) + 1, (int)Math.Ceiling(d[1] + d[3]) + 1, (int)(d[4] * 2), (int)(d[4] * 2)); N.CombineRgn(all, all, g, 2); N.DeleteObject(g); }
    bool ok = N.SetWindowRgn(win, all, true) != 0; if (!ok) N.DeleteObject(all); res["done"] = ok;
  }
  static void Quit(string how, Dictionary<string, object> res) {
    pin = false;
    if (how == "end") { End(res); return; } int n = 0;
    N.EnumWindows(delegate(IntPtr h, IntPtr x) {
      if (!Mine(h)) return true;
      if (how == "hide") { if (!N.IsWindowVisible(h)) return true; N.ShowWindow(h, 0); }
      else if (how == "sys") N.PostMessage(h, 0x112, new IntPtr(0xF060), IntPtr.Zero); else N.PostMessage(h, 0x10, IntPtr.Zero, IntPtr.Zero);
      n++; return true; }, IntPtr.Zero);
    res["count"] = n;
  }
  static bool Noise(string t) { return t.Length == 0 || t == "Default IME" || t == "MSCTFIME UI" || t == "CiceroUIWndFrame" || t == "DDE Server Window" || t == "Hidden Window" || t.StartsWith("GDI+", StringComparison.Ordinal); }
  static void End(Dictionary<string, object> res) { // 頼んでも終わらない時だけ。この窓だけの部品で、Claude本体が別に動いていると分かる時に限って終わらせる
    HashSet<uint> mine = new HashSet<uint>(), other = new HashSet<uint>(), main = new HashSet<uint>();
    N.EnumWindows(delegate(IntPtr h, IntPtr x) { uint p; N.GetWindowThreadProcessId(h, out p); string t = Title(h);
      if (Mine(h)) mine.Add(p); else if (!Noise(t)) { other.Add(p); if (t.StartsWith("Claude", StringComparison.Ordinal) && Proc(h).ToLowerInvariant().StartsWith("claude", StringComparison.Ordinal)) main.Add(p); } return true; }, IntPtr.Zero);
    int n = 0; foreach (uint p in mine) if (main.Count > 0 && !main.Contains(p) && !other.Contains(p)) try { Process.GetProcessById((int)p).Kill(); n++; } catch { }
    res["count"] = n;
  }
  // ---- 画面リモート用 ----
  // 通信を1回だけ行う。中身をファイルに書かず、このプログラムの中だけで受け渡す
  static int Fetch() {
    Dictionary<string, object> o = new Dictionary<string, object>(); o["ev"] = "net";
    try {
      Dictionary<string, object> m = Parse(new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false)).ReadLine());
      Uri u = new Uri(S(m, "url")); if (u.Scheme != "https" && !(u.Scheme == "http" && (u.Host == "localhost" || u.Host == "127.0.0.1"))) throw No("https only");
      System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072; System.Net.ServicePointManager.Expect100Continue = false;
      System.Net.HttpWebRequest q = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(u); int ms = (int)(D(m, "max") * 1000);
      q.Method = S(m, "method"); q.Timeout = ms; q.ReadWriteTimeout = ms; q.AllowAutoRedirect = false; q.UserAgent = "OmakaseButton"; q.Accept = "*/*"; q.KeepAlive = false;
      object v; if (m.TryGetValue("headers", out v) && v is System.Collections.IEnumerable) foreach (object x in (System.Collections.IEnumerable)v) {
        string l = x.ToString(); int c = l.IndexOf(':'); if (c < 1) continue; string k = l.Substring(0, c).Trim(), w = l.Substring(c + 1).Trim();
        if (k.ToLowerInvariant() == "accept") q.Accept = w; else if (k.ToLowerInvariant() == "content-type") q.ContentType = w; else if (k.ToLowerInvariant() == "user-agent") q.UserAgent = w; else q.Headers[k] = w; }
      if (S(m, "key").Length > 0) q.Headers["Authorization"] = "Bearer " + S(m, "key");
      if (Has(m, "body")) { byte[] b = Encoding.UTF8.GetBytes(S(m, "body")); if (q.ContentType == null) q.ContentType = "application/json"; q.ContentLength = b.Length; using (Stream t = q.GetRequestStream()) t.Write(b, 0, b.Length); }
      else if (q.Method != "GET") q.ContentLength = 0;
      System.Net.HttpWebResponse a; try { a = (System.Net.HttpWebResponse)q.GetResponse(); } catch (System.Net.WebException e) { a = e.Response as System.Net.HttpWebResponse; if (a == null) throw; }
      using (a) using (Stream t = a.GetResponseStream()) using (MemoryStream z = new MemoryStream()) { byte[] f = new byte[32768]; int n; while ((n = t.Read(f, 0, f.Length)) > 0) { z.Write(f, 0, n); if (z.Length > 8000000) throw No("too big"); } o["st"] = (int)a.StatusCode; o["b"] = Convert.ToBase64String(z.ToArray()); }
    } catch (System.Net.WebException e) { o["err"] = e.Message; o["unsent"] = e.Status == System.Net.WebExceptionStatus.NameResolutionFailure || e.Status == System.Net.WebExceptionStatus.ConnectFailure || e.Status == System.Net.WebExceptionStatus.SecureChannelFailure || e.Status == System.Net.WebExceptionStatus.ProxyNameResolutionFailure; }
    catch (Exception e) { o["err"] = e.Message; }
    Say(o); return 0;
  }
  // クラウド経由で見せる時。頼まれた時だけ1枚写し、前と同じなら送らない。暗号化はアプリ側で行う
  static int Watch() {
    StreamReader r = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false)); Dictionary<string, object> c = Parse(r.ReadLine()); Deny(c); bool ctl = B(c, "control");
    Dictionary<string, object> k = new Dictionary<string, object>(); k["ev"] = "ready"; k["name"] = Environment.MachineName;
#if TEST
    k["displays"] = new object[0];
#else
    Displays(k);
#endif
    Say(k); Rectangle a = Rectangle.Empty; string last = "", line;
    while ((line = r.ReadLine()) != null) {
      Dictionary<string, object> o = new Dictionary<string, object>();
      try {
        Dictionary<string, object> m = Parse(line); string cmd = S(m, "cmd");
        if (cmd == "stop") break;
        if (cmd == "act") {
          if (!ctl || a.IsEmpty) continue; Dictionary<string, object> q = m["o"] as Dictionary<string, object>;
#if TEST
          o["ev"] = "act"; o["o"] = q; Say(o);
#else
          if (q != null) RemoteAct(q, a);
#endif
          continue;
        }
        if (cmd != "snap") continue;
        byte[] j = null; int[] ws = { 1280, 1280, 1024, 800 }; long[] qs = { 55L, 35L, 35L, 30L };
        for (int i = 0; i < ws.Length; i++) { j = Snap(S(m, "display"), out a, ws[i], qs[i]); if (j.Length <= 170000) break; }
        if (j.Length > 170000) throw No("画面が大きすぎて送れませんでした");
        string x; using (System.Security.Cryptography.SHA256 sh = System.Security.Cryptography.SHA256.Create()) x = Convert.ToBase64String(sh.ComputeHash(j));
        o["ev"] = "shot"; o["n"] = m["n"]; if (x != last || B(m, "force")) o["d"] = Convert.ToBase64String(j); last = x;
      } catch (Exception e) { o["ev"] = "shot"; o["err"] = e.Message; }
      if (o.Count > 0) Say(o);
    }
    return 0;
  }
  public static byte[] Snap(string display, out Rectangle a) { return Snap(display, out a, 1280, 55L); }
  static byte[] Snap(string display, out Rectangle a, int maxW, long ql) {
#if TEST
    a = new Rectangle(0, 0, 1920, 1080); using (Bitmap b = new Bitmap(960, 540)) { using (Graphics g = Graphics.FromImage(b)) { g.Clear(Color.DarkBlue); g.FillRectangle(Brushes.Orange, 480, 0, 480, 540); } return Jpeg(b, 60L); }
#else
    a = AreaOf(display).Bounds; double k = Math.Max(1.0, a.Width / (double)maxW);
    using (Bitmap f = new Bitmap(a.Width, a.Height, PixelFormat.Format24bppRgb))
    using (Bitmap b = new Bitmap((int)(a.Width / k), (int)(a.Height / k), PixelFormat.Format24bppRgb)) {
      using (Graphics g = Graphics.FromImage(f)) {
        g.CopyFromScreen(a.Location, Point.Empty, a.Size);
        N.EnumWindows(delegate(IntPtr h, IntPtr x) { if (N.IsWindowVisible(h) && !N.IsIconic(h) && Private(h)) { int cl = 0; try { N.DwmGetWindowAttribute(h, 14, out cl, 4); } catch { } Rectangle r = Rect(h); if (cl == 0) hide.Add(r); } return true; }, IntPtr.Zero);
        foreach (Rectangle z in hide) { Rectangle c = Rectangle.Intersect(z, a0(a)); if (c.IsEmpty) continue; c.Offset(-a.X, -a.Y); g.FillRectangle(Brushes.DimGray, c); } hide.Clear();
        Point cp; if (!noCur && N.GetCursorPos(out cp) && a.Contains(cp)) using (Pen w = new Pen(Color.White, 6)) using (Pen e = new Pen(Color.OrangeRed, 3)) { Rectangle z = new Rectangle(cp.X - a.X - 11, cp.Y - a.Y - 11, 22, 22); g.DrawEllipse(w, z); g.DrawEllipse(e, z); }
      }
      using (Graphics g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.Bilinear; g.DrawImage(f, 0, 0, b.Width, b.Height); }
      return Jpeg(b, ql);
    }
#endif
  }
  static bool noCur;
  static Rectangle a0(Rectangle a) { return a; }
  static readonly List<Rectangle> hide = new List<Rectangle>();
  static bool Private(IntPtr h) { // 見せないと決めたアプリと、パスワード管理アプリ
    if (Denied(h)) return true; string p = Proc(h).ToLowerInvariant();
    foreach (string b in Block) if (b != "claude" && p.IndexOf(b, StringComparison.Ordinal) >= 0) return true; return false;
  }
  static byte[] Jpeg(Bitmap b, long q) {
    using (MemoryStream ms = new MemoryStream()) {
      ImageCodecInfo jpg = null; foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders()) if (c.MimeType == "image/jpeg") jpg = c;
      EncoderParameters ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, q); b.Save(ms, jpg, ep); return ms.ToArray();
    }
  }
  public static void SetDeny(Dictionary<string, object> m) { Deny(m); }
  public static void RemoteAct(Dictionary<string, object> o, Rectangle a) {
    string k = S(o, "k");
    if (k == "tap") {
      Point p = new Point(a.X + (int)(D(o, "x") * a.Width), a.Y + (int)(D(o, "y") * a.Height)); if (!a.Contains(p)) return;
      IntPtr h = N.GetAncestor(N.WindowFromPoint(p), 2); if (h == IntPtr.Zero || Private(h)) return;
      N.SetCursorPos(p.X, p.Y); Thread.Sleep(20); bool rb = Has(o, "b") && D(o, "b") == 1; N.mouse_event(rb ? 8u : 2u, 0, 0, 0, UIntPtr.Zero); N.mouse_event(rb ? 16u : 4u, 0, 0, 0, UIntPtr.Zero); return;
    }
    IntPtr f = N.GetAncestor(N.GetForegroundWindow(), 2); if (f == IntPtr.Zero || Private(f)) return;
    if (k == "text") { string t = S(o, "t"); if (t.Length > 2000) t = t.Substring(0, 2000); foreach (char c in t) { if (c == '\n') Tap(13); else if (c != '\r') N.Uni(c); Thread.Sleep(3); } }
    else if (k == "key") { string v = S(o, "v"); if (v == "enter" || v == "backspace" || v == "esc") Tap(Vk(v)); }
    else if (k == "scroll") N.mouse_event(0x800, 0, 0, S(o, "v") == "up" ? 360 : -360, UIntPtr.Zero);
  }
  public static void Say(object o) { lock (J) Send(o); }
  public static Dictionary<string, object> Parse(string t) { return new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(t); }
  public static string Str(Dictionary<string, object> m, string k) { return S(m, k); }
  public static bool Yes(Dictionary<string, object> m, string k) { return B(m, k); }
  static string Clip() {
    string t = ""; Thread th = new Thread(delegate() { try { if (Clipboard.ContainsText()) t = Clipboard.GetText(); } catch { } });
    th.SetApartmentState(ApartmentState.STA); th.Start(); th.Join(3000); return t;
  }
  static void Media(string k) {
    switch (k) { case "mute": Tap(0xAD); break; case "down": Tap(0xAE, 0xAE); break; case "up": Tap(0xAF, 0xAF); break; case "next": Tap(0xB0); break; case "play": Tap(0xB3); break; default: throw No("unknown key"); }
  }
  static void SetRegion(string side, string display, bool show) {
    Rectangle a = AreaOf(display).WorkingArea; int half = a.Width / 2;
    if (side == "left") a = new Rectangle(a.X, a.Y, half, a.Height);
    else if (side == "right") a = new Rectangle(a.X + half, a.Y, a.Width - half, a.Height);
    region = view = a; items.Clear();
    Ui(delegate {
      ov.Bounds = a; ov.Region0 = a; ov.ShowCur = false;
      if (show) { ov.Show(); ov.TopMost = true; } else ov.Hide();
      ov.Invalidate();
    });
  }

  static string Title(IntPtr h) { StringBuilder s = new StringBuilder(300); N.GetWindowText(h, s, 300); return s.ToString(); }
  static string Proc(IntPtr h) { uint p; N.GetWindowThreadProcessId(h, out p); try { return Process.GetProcessById((int)p).ProcessName; } catch { return ""; } }
  static bool Denied(IntPtr h) {
    if (deny.Length == 0) return false; string p = Proc(h), t = Title(h);
    foreach (string d in deny) if (p.IndexOf(d, StringComparison.CurrentCultureIgnoreCase) >= 0 || t.IndexOf(d, StringComparison.CurrentCultureIgnoreCase) >= 0) return true;
    return false;
  }
  static bool Blocked(IntPtr h) {
    if (Denied(h)) return true;
    string p = Proc(h).ToLowerInvariant(), t = Title(h);
    if (p.Length == 0) return true; // 正体が分からない窓（管理者権限など）は触らない
    if (t.IndexOf("おまかせボタン", StringComparison.Ordinal) >= 0) return true;
    foreach (string b in Block) if (p.IndexOf(b, StringComparison.Ordinal) >= 0) return true;
    return false;
  }
  static Rectangle Rect(IntPtr h) { N.RECT r; N.GetWindowRect(h, out r); return Rectangle.FromLTRB(r.L, r.T, r.R, r.B); }
  static List<IntPtr> Tops() {
    List<IntPtr> l = new List<IntPtr>();
    N.EnumWindows(delegate(IntPtr h, IntPtr x) {
      int cl = 0;
      if (h == ov0() || !N.IsWindowVisible(h) || N.IsIconic(h) || Title(h).Length == 0) return true;
      try { N.DwmGetWindowAttribute(h, 14, out cl, 4); } catch { }
      if (cl == 0 && Title(h) != "Program Manager") l.Add(h);
      return true;
    }, IntPtr.Zero);
    return l;
  }
  static IntPtr ovh = IntPtr.Zero;
  static IntPtr ov0() { if (ovh == IntPtr.Zero) Ui(delegate { ovh = ov.Handle; }); return ovh; }
  static IntPtr Now() { // 裏で作業中の窓。確認ダイアログが出ていればそちら
    if (aim == IntPtr.Zero || !N.IsWindowVisible(aim)) throw No("先にopenかbringで作業する窓を決めてください");
    IntPtr w = N.GetLastActivePopup(aim); return w != IntPtr.Zero && N.IsWindowVisible(w) ? w : aim;
  }
  static IntPtr At(Point p) {
    if (!back) return N.WindowFromPoint(p);
    IntPtr h = Now(); if (!Rect(h).Contains(p)) return IntPtr.Zero;
    for (int i = 0; i < 20; i++) { Point c = p; N.ScreenToClient(h, ref c); IntPtr k = N.RealChildWindowFromPoint(h, c); if (k == IntPtr.Zero || k == h) break; h = k; }
    return h;
  }
  static IntPtr RootAt(Point p) { if (back) return Rect(Now()).Contains(p) ? Now() : IntPtr.Zero; return N.GetAncestor(N.WindowFromPoint(p), 2); }
  // 題名のない小窓も含めて、利用者が「見せない」と決めたアプリの場所をぜんぶ集める
  static List<Rectangle> Hidden(List<IntPtr> tops) {
    List<Rectangle> l = new List<Rectangle>();
    foreach (IntPtr t in tops) if (Blocked(t)) l.Add(Rect(t));
    if (deny.Length > 0) N.EnumWindows(delegate(IntPtr h, IntPtr x) {
      int cl = 0; if (!N.IsWindowVisible(h) || N.IsIconic(h) || Title(h).Length > 0) return true;
      try { N.DwmGetWindowAttribute(h, 14, out cl, 4); } catch { }
      if (cl == 0 && Denied(h)) l.Add(Rect(h)); return true; }, IntPtr.Zero);
    return l;
  }

  static void Look(Dictionary<string, object> res) {
    List<IntPtr> tops = Tops(); IntPtr cur = IntPtr.Zero;
    if (back && aim == IntPtr.Zero) {
      List<string> l = new List<string>(); foreach (IntPtr t in tops) if (!Blocked(t)) l.Add("[out] " + Title(t));
      items.Clear(); res["items"] = new List<object>(); res["windows"] = l; res["w"] = 0; res["h"] = 0; return;
    }
    if (back) {
      cur = Now(); if (Blocked(cur)) throw No("この窓は安全のため操作できません");
      if (N.IsIconic(cur)) throw No("作業中の窓が最小化されています。元に戻してください");
      view = Rect(cur);
    } else view = region;
    int w = view.Width, h = view.Height; if (w < 8 || h < 8) throw No("窓が小さすぎます"); scale = Math.Max(1.0, Math.Max(w, h) / 1280.0);
    int iw = (int)(w / scale), ih = (int)(h / scale);
    using (Bitmap full = new Bitmap(w, h, PixelFormat.Format24bppRgb))
    using (Bitmap small = new Bitmap(iw, ih, PixelFormat.Format24bppRgb)) {
      using (Graphics g = Graphics.FromImage(full)) {
        if (back) { IntPtr dc = g.GetHdc(); bool ok = N.PrintWindow(cur, dc, 2); g.ReleaseHdc(dc); if (!ok) throw No("この窓は裏では見られません。「画面の上で」に変えてください"); }
        else {
          g.CopyFromScreen(view.Location, Point.Empty, view.Size);
          // 触ってはいけない窓は、写真からも隠す
          foreach (Rectangle z in Hidden(tops)) { Rectangle c = Rectangle.Intersect(z, view); if (c.IsEmpty) continue; c.Offset(-view.X, -view.Y); g.FillRectangle(Brushes.DimGray, c); }
        }
      }
      using (Graphics g = Graphics.FromImage(small)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(full, 0, 0, iw, ih); }
      using (MemoryStream ms = new MemoryStream()) {
        ImageCodecInfo jpg = null; foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders()) if (c.MimeType == "image/jpeg") jpg = c;
        EncoderParameters ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 72L);
        small.Save(ms, jpg, ep); res["image"] = Convert.ToBase64String(ms.ToArray());
      }
    }
    res["w"] = iw; res["h"] = ih;
    List<Item> found = new List<Item>(); List<string> names = new List<string>(); int n = 0;
    Stopwatch sw = Stopwatch.StartNew();
    if (back && !tops.Contains(cur)) tops.Insert(0, cur);
    foreach (IntPtr t in tops) {
      if (Blocked(t)) continue;
      bool inside = back ? t == cur : !Rectangle.Intersect(Rect(t), region).IsEmpty;
      names.Add((inside ? "[in] " : "[out] ") + Title(t));
      if (!inside || n >= 4 || sw.ElapsedMilliseconds > 7000) continue;
      n++;
      List<Item> part = new List<Item>(); IntPtr root = t;
      Thread th = new Thread(delegate() { try { Collect(root, part); } catch { } });
      th.SetApartmentState(ApartmentState.MTA); th.IsBackground = true; th.Start();
      th.Join(5000);
      lock (part) found.AddRange(part);
    }
    if (found.Count > 140) found.RemoveRange(140, found.Count - 140);
    items = found;
    List<object> outl = new List<object>();
    for (int i = 0; i < found.Count; i++) {
      Item it = found[i]; Dictionary<string, object> o = new Dictionary<string, object>();
      o["n"] = i; o["role"] = it.Role; o["name"] = it.Name;
      o["x"] = (int)((it.C.X - view.X) / scale); o["y"] = (int)((it.C.Y - view.Y) / scale);
      if (it.Pw) o["password"] = true;
      outl.Add(o);
    }
    res["items"] = outl; res["windows"] = names;
  }

  static void Collect(IntPtr root, List<Item> into) {
    ControlType[] k = { ControlType.Button, ControlType.Edit, ControlType.Hyperlink, ControlType.MenuItem, ControlType.CheckBox, ControlType.RadioButton,
      ControlType.ComboBox, ControlType.ListItem, ControlType.TabItem, ControlType.TreeItem, ControlType.SplitButton, ControlType.Document, ControlType.DataItem };
    Condition[] cs = new Condition[k.Length];
    for (int i = 0; i < k.Length; i++) cs[i] = new PropertyCondition(AutomationElement.ControlTypeProperty, k[i]);
    CacheRequest cr = new CacheRequest(); cr.TreeScope = TreeScope.Element;
    cr.Add(AutomationElement.NameProperty); cr.Add(AutomationElement.BoundingRectangleProperty);
    cr.Add(AutomationElement.ControlTypeProperty); cr.Add(AutomationElement.IsPasswordProperty);
    AutomationElementCollection all;
    using (cr.Activate())
      all = AutomationElement.FromHandle(root).FindAll(TreeScope.Descendants, new AndCondition(
        new PropertyCondition(AutomationElement.IsOffscreenProperty, false), new OrCondition(cs)));
    foreach (AutomationElement e in all) {
      System.Windows.Rect r = e.Cached.BoundingRectangle;
      if (r.IsEmpty || r.Width < 3 || r.Height < 3) continue;
      Point c = new Point((int)(r.X + r.Width / 2), (int)(r.Y + r.Height / 2));
      if (!view.Contains(c) || RootAt(c) != root) continue;
      string nm = (e.Cached.Name ?? "").Replace("\r", " ").Replace("\n", " "); if (nm.Length > 70) nm = nm.Substring(0, 70);
      Item it = new Item(); it.El = e; it.Root = root; it.C = c; it.Name = nm; it.Pw = e.Cached.IsPassword;
      it.Role = e.Cached.ControlType.ProgrammaticName.Replace("ControlType.", "");
      lock (into) { into.Add(it); if (into.Count >= 140) return; }
    }
  }

  // 命令の行き先を決め、範囲と禁止の窓を必ず確かめる
  static Point Target(Dictionary<string, object> m, out Item it) {
    it = null; Point p; if (back) view = Rect(Now());
    if (Has(m, "n")) {
      int i = (int)D(m, "n"); if (i < 0 || i >= items.Count) throw No("その番号の部品はありません");
      it = items[i]; p = it.C;
      try { System.Windows.Rect r = it.El.Current.BoundingRectangle; if (!r.IsEmpty) p = new Point((int)(r.X + r.Width / 2), (int)(r.Y + r.Height / 2)); }
      catch { throw No("その部品はもう画面にありません"); }
      if (RootAt(p) != it.Root) throw No("別の窓が上に重なっています");
    } else if (Has(m, "x") && Has(m, "y")) p = new Point(view.X + (int)(D(m, "x") * scale), view.Y + (int)(D(m, "y") * scale));
    else throw No("場所の指定がありません");
    Guard(p);
    Glide(p);
    Guard(p);
    lastRoot = RootAt(p); lastWnd = At(p);
    return p;
  }
  static void Guard(Point p) {
    if (!(back ? view : region).Contains(p)) throw No("Claudeの担当範囲の外なので操作できません");
    IntPtr r = RootAt(p); if (r == IntPtr.Zero || Blocked(r)) throw No("この窓は安全のため操作できません");
  }
  static void Glide(Point to) {
    if (back) return;
    Point from = ov.ShowCur ? ov.Cur : new Point(region.X + region.Width / 2, region.Y + region.Height / 2);
    for (int i = 1; i <= 12; i++) {
      double q = i / 12.0; q = 1 - (1 - q) * (1 - q);
      Point c = new Point((int)(from.X + (to.X - from.X) * q), (int)(from.Y + (to.Y - from.Y) * q));
      Ui(delegate { ov.ShowCur = true; ov.Cur = c; ov.Invalidate(); }); Thread.Sleep(16);
    }
  }
  static IntPtr L(int x, int y) { return new IntPtr((y << 16) | (x & 0xFFFF)); }

  static void Click(Dictionary<string, object> m, Dictionary<string, object> res) {
    Item it; Point p = Target(m, out it); string b = S(m, "button"); bool dbl = B(m, "double");
    if (B(m, "real")) {
      if (!real) throw No("本物のマウスを借りる設定がオフです");
      Point old; N.GetCursorPos(out old); N.SetCursorPos(p.X, p.Y); Thread.Sleep(30);
      uint d = b == "right" ? 8u : 2u, u = b == "right" ? 16u : 4u;
      for (int i = 0; i < (dbl ? 2 : 1); i++) { N.mouse_event(d, 0, 0, 0, UIntPtr.Zero); N.mouse_event(u, 0, 0, 0, UIntPtr.Zero); Thread.Sleep(40); }
      N.SetCursorPos(old.X, old.Y); res["via"] = "real"; return;
    }
    if (it != null && b != "right" && !dbl) {
      object o;
      try {
        if (it.El.TryGetCurrentPattern(InvokePattern.Pattern, out o)) { InvokeSoon((InvokePattern)o); res["via"] = "invoke"; return; }
        if (it.El.TryGetCurrentPattern(SelectionItemPattern.Pattern, out o)) { ((SelectionItemPattern)o).Select(); res["via"] = "select"; return; }
        if (it.El.TryGetCurrentPattern(TogglePattern.Pattern, out o)) { ((TogglePattern)o).Toggle(); res["via"] = "toggle"; return; }
        if (it.El.TryGetCurrentPattern(ExpandCollapsePattern.Pattern, out o)) {
          ExpandCollapsePattern x = (ExpandCollapsePattern)o;
          if (x.Current.ExpandCollapseState == ExpandCollapseState.Expanded) x.Collapse(); else x.Expand();
          res["via"] = "expand"; return; }
      } catch (ElementNotEnabledException) { throw No("その部品は今は押せません"); }
      catch (InvalidOperationException) { }
    }
    IntPtr h = At(p); Point c = p; N.ScreenToClient(h, ref c); IntPtr l = L(c.X, c.Y);
    uint dn = b == "right" ? 0x204u : 0x201u, up = b == "right" ? 0x205u : 0x202u, dd = b == "right" ? 0x206u : 0x203u;
    IntPtr held = new IntPtr(b == "right" ? 2 : 1);
    N.PostMessage(h, 0x200, IntPtr.Zero, l); Thread.Sleep(20);
    if (!N.PostMessage(h, dn, held, l)) throw No("この窓には届きませんでした（管理者権限の窓かもしれません）");
    N.PostMessage(h, up, IntPtr.Zero, l);
    if (dbl) { Thread.Sleep(40); N.PostMessage(h, dd, held, l); N.PostMessage(h, up, IntPtr.Zero, l); }
    res["via"] = "message";
  }
  // Invoke は相手がダイアログを出すと戻ってこないことがあるので、別スレッドで呼ぶ
  static void InvokeSoon(InvokePattern ip) {
    Exception err = null;
    Thread t = new Thread(delegate() { try { ip.Invoke(); } catch (Exception e) { err = e; } });
    t.IsBackground = true; t.SetApartmentState(ApartmentState.MTA); t.Start();
    if (t.Join(1500) && err != null) { if (err is InvalidOperationException || err is ElementNotEnabledException) throw err; throw No(err.Message); }
  }

  static void NoPassword(AutomationElement e) {
    bool pw = false; try { pw = e != null && e.Current.IsPassword; } catch { }
    if (pw) throw No("パスワード欄には入力しません。ご本人が入力してください");
  }
  static IntPtr FocusOf(IntPtr root) {
    uint pid, tid = N.GetWindowThreadProcessId(root, out pid); N.GUI g = new N.GUI(); g.cb = Marshal.SizeOf(typeof(N.GUI));
    if (N.GetGUIThreadInfo(tid, ref g) && g.focus != IntPtr.Zero && N.GetAncestor(g.focus, 2) == root) return g.focus;
    return lastWnd != IntPtr.Zero ? lastWnd : root;
  }
  static void TypeText(Dictionary<string, object> m, Dictionary<string, object> res) {
    Item it; Point p = Target(m, out it); string text = S(m, "text"); bool add = B(m, "append");
    AutomationElement el = it != null ? it.El : null;
    if (back && el == null) throw No("裏での入力は、部品番号nで指定してください");
    if (el == null) try { el = AutomationElement.FromPoint(new System.Windows.Point(p.X, p.Y)); } catch { }
    if (it != null && it.Pw) throw No("パスワード欄には入力しません。ご本人が入力してください");
    NoPassword(el);
    if (!B(m, "real") && el != null) {
      object o;
      try {
        if (el.TryGetCurrentPattern(ValuePattern.Pattern, out o) && !((ValuePattern)o).Current.IsReadOnly) {
          ValuePattern v = (ValuePattern)o; string want = (add ? v.Current.Value : "") + text;
          v.SetValue(want); // 欄に直接入れる。SetFocus は利用者の入力先を奪うので使わない
         
          res["via"] = "value"; return;
        }
      } catch (InvalidOperationException) { }
    }
    if (B(m, "real")) {
      if (!real) throw No("本物のキーボードを借りる設定がオフです");
      Dictionary<string, object> c = new Dictionary<string, object>(); c["x"] = (p.X - view.X) / scale; c["y"] = (p.Y - view.Y) / scale; c["real"] = true;
      Click(c, res); Thread.Sleep(150); FocusCheck(); NoPassword(Focused());
      foreach (char ch in text) { if (ch == '\r') continue; if (ch == '\n') Tap(13); else N.Uni(ch); Thread.Sleep(5); if ((int)ch % 16 == 0) FocusCheck(); }
      res["via"] = "real"; return;
    }
    Dictionary<string, object> k = new Dictionary<string, object>(); k["x"] = (p.X - view.X) / scale; k["y"] = (p.Y - view.Y) / scale;
    Click(k, res); Thread.Sleep(150);
    IntPtr f = FocusOf(lastRoot);
    foreach (char ch in text) { if (ch == '\r') continue; N.PostMessage(f, 0x102, new IntPtr(ch == '\n' ? 13 : ch), new IntPtr(1)); Thread.Sleep(4); }
    res["via"] = "char";
  }
  static AutomationElement Focused() { try { return AutomationElement.FocusedElement; } catch { return null; } }
  static void FocusCheck() {
    IntPtr f = N.GetAncestor(N.GetForegroundWindow(), 2);
    if (f != lastRoot || Blocked(f)) throw No("入力先の窓が前に出ていないので止めました");
  }

  static void Tap(params byte[] ks) {
    foreach (byte k in ks) N.keybd_event(k, 0, 0, UIntPtr.Zero);
    for (int i = ks.Length - 1; i >= 0; i--) N.keybd_event(ks[i], 0, 2, UIntPtr.Zero);
  }
  static byte Vk(string s) {
    switch (s.Trim().ToLowerInvariant()) {
      case "enter": return 13; case "tab": return 9; case "esc": case "escape": return 27; case "backspace": return 8; case "delete": return 46;
      case "space": return 32; case "up": return 38; case "down": return 40; case "left": return 37; case "right": return 39;
      case "home": return 36; case "end": return 35; case "pageup": return 33; case "pagedown": return 34; case "f5": return 116;
      case "ctrl": return 17; case "shift": return 16; case "alt": return 18;
    }
    if (s.Length == 1 && char.IsLetterOrDigit(s[0]) && s[0] < 128) return (byte)char.ToUpperInvariant(s[0]);
    throw No("使えないキーです: " + s);
  }
  static void Key(Dictionary<string, object> m, Dictionary<string, object> res) {
    string[] ks = S(m, "key").Split('+'); byte[] v = new byte[ks.Length]; for (int i = 0; i < ks.Length; i++) v[i] = Vk(ks[i]);
    if (lastRoot == IntPtr.Zero || !N.IsWindowVisible(lastRoot)) throw No("先に入力先をクリックしてください");
    Rectangle r = Rectangle.Intersect(Rect(lastRoot), region); if ((back ? lastRoot != Now() : r.IsEmpty) || Blocked(lastRoot)) throw No("Claudeの担当範囲の外なので操作できません");
    if (B(m, "real")) {
      if (!real) throw No("本物のキーボードを借りる設定がオフです");
      N.SetForegroundWindow(lastRoot); Thread.Sleep(120); FocusCheck(); Tap(v); res["via"] = "real"; return;
    }
    if (v.Length > 1) throw No("同時押しは「本物を借りる」設定がオンのときだけ使えます");
    IntPtr f = FocusOf(lastRoot); uint sc = N.MapVirtualKey(v[0], 0);
    N.PostMessage(f, 0x100, new IntPtr(v[0]), new IntPtr((int)(1 | (sc << 16))));
    N.PostMessage(f, 0x101, new IntPtr(v[0]), new IntPtr(unchecked((int)(0xC0000001u | (sc << 16)))));
    res["via"] = "message";
  }
  static void Scroll(Dictionary<string, object> m) {
    Item it; Point p = Target(m, out it); int d = S(m, "dir") == "up" ? 120 : -120;
    IntPtr h = At(p);
    for (int i = 0; i < 4; i++) { N.PostMessage(h, 0x20A, new IntPtr(d << 16), L(p.X, p.Y)); Thread.Sleep(30); }
  }

  static void Fit(IntPtr h, bool isNew) {
    if (Blocked(h)) throw No("この窓は安全のため操作できません");
    if (back) {
      if (N.IsIconic(h)) { N.ShowWindow(h, 4); Thread.Sleep(120); }
      if (!isNew) { aim = lastRoot = lastWnd = h; return; }
    }
    if (N.IsZoomed(h) || N.IsIconic(h)) { N.ShowWindow(h, 4); Thread.Sleep(120); }
    // 倍率の違う画面へ移すと大きさが変わることがあるので2回合わせる
    for (int i = 0; i < 2; i++) N.SetWindowPos(h, back ? new IntPtr(1) : IntPtr.Zero, region.X, region.Y, region.Width, region.Height, 0x10);
    aim = h; lastRoot = h; lastWnd = h;
  }
  static void Open(string target, Dictionary<string, object> res) {
    IntPtr prev = N.GetForegroundWindow(); HashSet<IntPtr> before = new HashSet<IntPtr>(Tops()); Uri u;
    if (Uri.TryCreate(target, UriKind.Absolute, out u) && (u.Scheme == "http" || u.Scheme == "https")) {
      string id = ""; try { using (Microsoft.Win32.RegistryKey k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https\UserChoice")) id = (string)k.GetValue("ProgId") ?? ""; } catch { }
      string exe = id.StartsWith("Chrome") ? "chrome.exe" : id.StartsWith("MSEdge") ? "msedge.exe" : id.StartsWith("Firefox") ? "firefox.exe" : id.StartsWith("Brave") ? "brave.exe" : null;
      string url = u.AbsoluteUri.Replace("\"", "%22");
      try { if (exe == null) throw No(""); Process.Start(exe, (exe == "firefox.exe" ? "-new-window" : "--new-window") + " \"" + url + "\""); } catch { Process.Start(url); }
      res["opened"] = u.Host;
    } else {
      string best = null, path = null;
      Thread t = new Thread(delegate() { try {
        dynamic sh = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
        foreach (dynamic i in sh.NameSpace("shell:AppsFolder").Items()) {
          string n = i.Name; if (n.IndexOf(target, StringComparison.CurrentCultureIgnoreCase) < 0) continue;
          if (best == null || n.Length < best.Length) { best = n; path = i.Path; }
        } } catch { } });
      t.SetApartmentState(ApartmentState.STA); t.Start(); t.Join(8000);
      if (target.Trim().Length == 0 || path == null) throw No("「" + target + "」というアプリが見つかりません");
      Process.Start("explorer.exe", "\"shell:AppsFolder\\" + path + "\""); res["opened"] = best;
    }
    WaitNew(before, prev, res);
  }
  static void WaitNew(HashSet<IntPtr> before, IntPtr prev, Dictionary<string, object> res) {
    for (int i = 0; i < 40; i++) {
      Thread.Sleep(200);
      foreach (IntPtr h in Tops()) if (!before.Contains(h) && !Blocked(h) && Rect(h).Width > 200) { Thread.Sleep(500); Fit(h, true); res["window"] = Title(h); return; }
    }
    res["window"] = null;
  }
  static void Bring(string title, Dictionary<string, object> res) {
    if (title.Trim().Length == 0) throw No("窓の名前がありません");
    foreach (IntPtr h in Tops()) if (!Blocked(h) && Title(h).IndexOf(title, StringComparison.CurrentCultureIgnoreCase) >= 0) { Fit(h, false); res["window"] = Title(h); return; }
    throw No("その窓は見つかりません");
  }
}

// 画面リモート。同じネットワークの相手と、サーバーを通さず直接つながる。
// パスワードから作った鍵で相手を確かめ（パスワード自体は送らない）、本人の承認のあとに、暗号化した画面を送る。
static class Share {
  class Ses { public string Sid, Nonce, C = "", Name = "", Ip = ""; public int State; public long Seq, SeqA; public DateTime Seen = DateTime.UtcNow; public byte[] E, M; }
  static readonly Dictionary<string, Ses> all = new Dictionary<string, Ses>(); static readonly object gate = new object();
  static byte[] aesK, macK, salt; const int Iter = 120000; static int fails; static bool control, dead; static string display = "", page = ""; static Rectangle area;
  static string Hx(byte[] b) { StringBuilder s = new StringBuilder(b.Length * 2); foreach (byte x in b) s.Append(x.ToString("x2")); return s.ToString(); }
  static byte[] Un(string s) { if (s.Length % 2 != 0) throw new FormatException(); byte[] b = new byte[s.Length / 2]; for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(s.Substring(i * 2, 2), 16); return b; }
  static byte[] Rnd(int n) { byte[] b = new byte[n]; using (System.Security.Cryptography.RandomNumberGenerator r = System.Security.Cryptography.RandomNumberGenerator.Create()) r.GetBytes(b); return b; }
  static byte[] H(byte[] k, params byte[][] p) { using (System.Security.Cryptography.HMACSHA256 h = new System.Security.Cryptography.HMACSHA256(k)) using (MemoryStream ms = new MemoryStream()) { foreach (byte[] x in p) ms.Write(x, 0, x.Length); return h.ComputeHash(ms.ToArray()); } }
  static byte[] T(string s) { return Encoding.UTF8.GetBytes(s); }
  static bool Same(byte[] a, byte[] b) { int d = a.Length ^ b.Length; for (int i = 0; i < a.Length && i < b.Length; i++) d |= a[i] ^ b[i]; return d == 0; }
  static byte[] Crypt(byte[] key, byte[] iv, byte[] data, bool enc) {
    using (System.Security.Cryptography.Aes a = System.Security.Cryptography.Aes.Create()) { a.KeySize = 256; a.Key = key; a.IV = iv; a.Mode = System.Security.Cryptography.CipherMode.CBC; a.Padding = System.Security.Cryptography.PaddingMode.PKCS7;
      using (System.Security.Cryptography.ICryptoTransform t = enc ? a.CreateEncryptor() : a.CreateDecryptor()) return t.TransformFinalBlock(data, 0, data.Length); }
  }
  static Dictionary<string, object> O(params object[] kv) { Dictionary<string, object> d = new Dictionary<string, object>(); for (int i = 0; i < kv.Length; i += 2) d[(string)kv[i]] = kv[i + 1]; return d; }
  static bool Near(System.Net.IPAddress ip) { // 家の中のネットワークと、Tailscaleなどの自分専用ネットワークだけ
    byte[] b = ip.GetAddressBytes(); if (b.Length != 4) return false;
    return b[0] == 10 || b[0] == 127 || (b[0] == 172 && b[1] >= 16 && b[1] < 32) || (b[0] == 192 && b[1] == 168) || (b[0] == 100 && b[1] >= 64 && b[1] < 128);
  }
  public static int Run() {
    StreamReader r = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false)); Dictionary<string, object> c = Program.Parse(r.ReadLine());
    string pw = Program.Str(c, "password"); if (pw.Length < 8) { Program.Say(O("ev", "error", "text", "パスワードは8文字以上にしてください")); return 1; }
    control = Program.Yes(c, "control"); display = Program.Str(c, "display"); page = Program.Str(c, "page"); Program.SetDeny(c); salt = Rnd(16);
    using (System.Security.Cryptography.Rfc2898DeriveBytes d = new System.Security.Cryptography.Rfc2898DeriveBytes(T(pw), salt, Iter, System.Security.Cryptography.HashAlgorithmName.SHA256)) { aesK = d.GetBytes(32); macK = d.GetBytes(32); }
    System.Net.Sockets.TcpListener l = null; int port = 47800;
    for (; port < 47810; port++) try { l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Any, port); l.Start(); break; } catch { l = null; }
    if (l == null) { Program.Say(O("ev", "error", "text", "通信の入口を開けませんでした")); return 1; }
    List<string> urls = new List<string>();
    foreach (System.Net.NetworkInformation.NetworkInterface n in System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces()) if (n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up)
      foreach (System.Net.NetworkInformation.UnicastIPAddressInformation a in n.GetIPProperties().UnicastAddresses) if (a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && Near(a.Address) && !System.Net.IPAddress.IsLoopback(a.Address)) urls.Add("http://" + a.Address + ":" + port + "/");
    Program.Say(O("ev", "ready", "urls", urls, "port", port));
    Thread t = new Thread(delegate() { while (!dead) { System.Net.Sockets.TcpClient k; try { k = l.AcceptTcpClient(); } catch { return; } ThreadPool.QueueUserWorkItem(delegate { try { Serve(k); } catch { } finally { k.Close(); } }); } }); t.IsBackground = true; t.Start();
    Thread w = new Thread(delegate() { while (!dead) { Thread.Sleep(3000); lock (gate) { List<string> old = new List<string>(); foreach (Ses s in all.Values) if ((DateTime.UtcNow - s.Seen).TotalSeconds > (s.State == 1 ? 120 : 20)) old.Add(s.Sid); foreach (string x in old) { if (all[x].State == 2) Program.Say(O("ev", "off", "name", all[x].Name)); all.Remove(x); } } } }); w.IsBackground = true; w.Start();
    string line; while (!dead && (line = r.ReadLine()) != null) { try { Dictionary<string, object> m = Program.Parse(line); string cmd = Program.Str(m, "cmd");
        if (cmd == "stop") break; lock (gate) { Ses s; if (all.TryGetValue(Program.Str(m, "sid"), out s) && s.State == 1) { s.State = cmd == "allow" ? 2 : 3; s.Seen = DateTime.UtcNow; } } } catch { } }
    dead = true; l.Stop(); return 0;
  }
  static void Reply(Stream st, string code, string type, byte[] b, string extra) {
    byte[] h = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + "\r\nContent-Type: " + type + "\r\nContent-Length: " + b.Length + "\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff\r\nX-Frame-Options: DENY\r\nReferrer-Policy: no-referrer\r\nContent-Security-Policy: default-src 'self' 'unsafe-inline' blob:; frame-ancestors 'none'\r\n" + extra + "Connection: close\r\n\r\n");
    st.Write(h, 0, h.Length); st.Write(b, 0, b.Length); st.Flush();
  }
  static void Json(Stream st, params object[] kv) { Reply(st, "200 OK", "application/json; charset=utf-8", T(new JavaScriptSerializer().Serialize(O(kv))), ""); }
  static void Serve(System.Net.Sockets.TcpClient k) {
    k.ReceiveTimeout = 10000; k.SendTimeout = 15000; System.Net.IPAddress ip = ((System.Net.IPEndPoint)k.Client.RemoteEndPoint).Address; if (!Near(ip)) return;
    Stream st = k.GetStream(); MemoryStream hd = new MemoryStream(); int e = 0;
    while (e < 4) { int b = st.ReadByte(); if (b < 0 || hd.Length > 8192) return; hd.WriteByte((byte)b); e = (b == (e % 2 == 0 ? 13 : 10)) ? e + 1 : (b == 13 ? 1 : 0); }
    string[] ls = Encoding.ASCII.GetString(hd.ToArray()).Split(new[] { "\r\n" }, StringSplitOptions.None); string[] q = ls[0].Split(' '); if (q.Length < 2) return;
    int len = 0; string host = ""; foreach (string x in ls) { if (x.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)) int.TryParse(x.Substring(15).Trim(), out len); if (x.StartsWith("Host:", StringComparison.OrdinalIgnoreCase)) host = x.Substring(5).Trim().Split(':')[0]; }
    System.Net.IPAddress hi; if (!System.Net.IPAddress.TryParse(host, out hi)) { Reply(st, "403 Forbidden", "text/plain", T("no"), ""); return; }
    if (q[0] == "GET") { if (q[1] == "/") Reply(st, "200 OK", "text/html; charset=utf-8", T(page), ""); else Reply(st, "404 Not Found", "text/plain", T("no"), ""); return; }
    if (q[0] != "POST" || len < 0 || len > 65536) return; byte[] body = new byte[len]; int got = 0; while (got < len) { int n = st.Read(body, got, len - got); if (n <= 0) return; got += n; }
    Dictionary<string, object> m = Program.Parse(Encoding.UTF8.GetString(body)); string sid = Program.Str(m, "sid"); Ses s = null;
    if (q[1] == "/hello") { lock (gate) { if (all.Count >= 8) { Json(st, "err", "混み合っています。少し待ってください。"); return; } s = new Ses(); s.Sid = Hx(Rnd(16)); s.Nonce = Hx(Rnd(16)); s.Ip = ip.ToString(); all[s.Sid] = s; } Json(st, "salt", Hx(salt), "iter", Iter, "sid", s.Sid, "n", s.Nonce); return; }
    lock (gate) all.TryGetValue(sid, out s); if (s == null || s.Ip != ip.ToString()) { Json(st, "err", "つながりが切れました。もう一度つないでください。"); return; }
    if (q[1] == "/auth") {
      string c = Program.Str(m, "c"), name = Program.Str(m, "name"); bool ok; lock (gate) { if (s.State != 0) return; ok = c.Length == 32 && Same(Un(Program.Str(m, "mac")), H(macK, T("auth|" + sid + "|" + s.Nonce + "|" + c + "|" + name))); if (!ok) { all.Remove(sid); fails++; } }
      if (!ok) { Thread.Sleep(1000); Json(st, "err", "パスワードが違います。"); if (fails >= 5) { Program.Say(O("ev", "locked")); dead = true; Environment.Exit(0); } return; }
      bool busy = false; lock (gate) foreach (Ses o in all.Values) if (o != s && (o.State == 1 || o.State == 2)) busy = true; if (busy) { Json(st, "err", "ほかの端末がつないでいます。"); return; }
      s.C = c; s.Name = name; s.E = H(aesK, T("e|" + s.Nonce + "|" + c)); s.M = H(macK, T("m|" + s.Nonce + "|" + c)); s.Seen = DateTime.UtcNow; s.State = 1; Program.Say(O("ev", "ask", "sid", sid, "name", name, "ip", s.Ip)); Json(st, "ok", true, "proof", Hx(H(macK, T("srv|" + sid + "|" + c)))); return;
    }
    if (s.State == 0) return; long seq; long.TryParse(Program.Str(m, "seq"), out seq); string data = Program.Str(m, "data"); bool go = q[1] == "/go"; if (!go && q[1] != "/act") return;
    if (!Same(Un(Program.Str(m, "mac")), H(s.M, T((go ? "go|" + sid + "|" + seq : "ac|" + sid + "|" + seq + "|" + data))))) return;
    lock (s) { if (seq <= (go ? s.Seq : s.SeqA)) return; if (go) s.Seq = seq; else s.SeqA = seq; s.Seen = DateTime.UtcNow; }
    if (s.State == 1) { Json(st, "wait", true); return; } if (s.State == 3) { Json(st, "err", "パソコン側で断られました。"); lock (gate) all.Remove(sid); return; }
    if (go) { byte[] iv = Rnd(16), ct; lock (gate) { byte[] j = Program.Snap(display, out area); ct = Crypt(s.E, iv, j, true); } byte[] mac = H(s.M, T("fr|" + seq + "|"), iv, ct); byte[] o = new byte[16 + ct.Length + 32]; iv.CopyTo(o, 0); ct.CopyTo(o, 16); mac.CopyTo(o, 16 + ct.Length); Reply(st, "200 OK", "application/octet-stream", o, "X-Control: " + (control ? "1" : "0") + "\r\n"); return; }
    if (!control) { Json(st, "err", "見るだけの設定です。"); return; }
    byte[] raw = Un(data); byte[] iv2 = new byte[16], c2 = new byte[raw.Length - 16]; Array.Copy(raw, iv2, 16); Array.Copy(raw, 16, c2, 0, c2.Length); Dictionary<string, object> act = Program.Parse(Encoding.UTF8.GetString(Crypt(s.E, iv2, c2, false)));
#if TEST
    Program.Say(O("ev", "act", "o", act));
#else
    Program.RemoteAct(act, area);
#endif
    Json(st, "ok", true);
  }
}

// Googleログイン。いつものブラウザでログインのページを開き、結果はこのパソコンの中（localhost）だけで受け取る。
// パスワードはGoogleの画面に入れるもので、このアプリには届かない。
static class Auth {
#if TEST
  static readonly string Token = Environment.GetEnvironmentVariable("T_TOKEN"), GPage = "https://accounts.google.com/x", GToken = Token + "g", GRevoke = Token + "revoke";
#else
  const string Token = "https://securetoken.googleapis.com/v1/token", GPage = "https://accounts.google.com/o/oauth2/v2/auth", GToken = "https://oauth2.googleapis.com/token", GRevoke = "https://oauth2.googleapis.com/revoke";
#endif
  static string E(string s) { return Uri.EscapeDataString(s); }
  static void Front(string mark) { // 開いたログインのページが、ほかの窓の後ろにかくれないように前へ出す
    Thread t = new Thread(delegate() { try { for (int i = 0; i < 60; i++) { Thread.Sleep(200); IntPtr hit = IntPtr.Zero;
        N.EnumWindows(delegate(IntPtr h, IntPtr x) { if (!N.IsWindowVisible(h)) return true; StringBuilder b = new StringBuilder(300); N.GetWindowText(h, b, 300); if (b.ToString().IndexOf(mark, StringComparison.Ordinal) < 0) return true; hit = h; return false; }, IntPtr.Zero);
        if (hit == IntPtr.Zero) continue; if (N.IsIconic(hit)) N.ShowWindow(hit, 9);
        uint pid, a = N.GetWindowThreadProcessId(N.GetForegroundWindow(), out pid), me = N.GetCurrentThreadId(); bool at = a != 0 && a != me && N.AttachThreadInput(me, a, true);
        try { N.SetForegroundWindow(hit); } finally { if (at) N.AttachThreadInput(me, a, false); } return; } } catch { } });
    t.IsBackground = true; t.Start();
  }
  static string Rnd() { byte[] b = new byte[32]; using (System.Security.Cryptography.RandomNumberGenerator r = System.Security.Cryptography.RandomNumberGenerator.Create()) r.GetBytes(b); return Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_'); }
  static Dictionary<string, object> O(params object[] kv) { Dictionary<string, object> d = new Dictionary<string, object>(); for (int i = 0; i < kv.Length; i += 2) d[(string)kv[i]] = kv[i + 1]; return d; }
  static int Bad(string code, string text) { Program.Say(O("ev", "error", "code", code, "text", text)); return 1; }
  static int Give(string key, string refresh, string access) {
    System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072;
    System.Net.HttpWebRequest q = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(Token + "?key=" + E(key)); q.Method = "POST"; q.ContentType = "application/x-www-form-urlencoded"; q.Timeout = 30000; q.AllowAutoRedirect = false;
    byte[] b = Encoding.ASCII.GetBytes("grant_type=refresh_token&refresh_token=" + E(refresh)); q.ContentLength = b.Length; System.Net.WebResponse r;
    try { using (Stream s = q.GetRequestStream()) s.Write(b, 0, b.Length); r = q.GetResponse(); } catch (System.Net.WebException e) { if (e.Response == null) return Bad("offline", "Googleにつながりませんでした"); r = e.Response; }
    Dictionary<string, object> m; using (r) using (StreamReader t = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) m = Program.Parse(t.ReadToEnd());
    object x; if (m.TryGetValue("error", out x)) { Dictionary<string, object> d = x as Dictionary<string, object>; string c = d == null ? Convert.ToString(x) : Program.Str(d, "message"); return Bad(c, c); }
    m["ev"] = "done"; m["access"] = access; Program.Say(m); return 0;
  }
  static void Reply(Stream s, string code, string type, string text) {
    byte[] o = Encoding.UTF8.GetBytes(text), hd = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + "\r\nContent-Type: " + type + "; charset=utf-8\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nX-Frame-Options: DENY\r\nContent-Length: " + o.Length + "\r\nConnection: close\r\n\r\n");
    s.Write(hd, 0, hd.Length); s.Write(o, 0, o.Length); s.Flush();
  }
  // ずっと使える許可。利用者が自分で作った「自分専用」のクライアントで、更新用の鍵をもらう
  static Dictionary<string, object> Post(string url, string form) {
    System.Net.ServicePointManager.SecurityProtocol |= (System.Net.SecurityProtocolType)3072;
    System.Net.HttpWebRequest q = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url); q.Method = "POST"; q.ContentType = "application/x-www-form-urlencoded"; q.Timeout = 30000; q.AllowAutoRedirect = false;
    byte[] b = Encoding.ASCII.GetBytes(form); q.ContentLength = b.Length; using (Stream s = q.GetRequestStream()) s.Write(b, 0, b.Length);
    System.Net.WebResponse r; try { r = q.GetResponse(); } catch (System.Net.WebException e) { if (e.Response == null) throw new Exception("Googleにつながりませんでした"); r = e.Response; }
    using (r) using (StreamReader t = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) { string x = t.ReadToEnd(); return x.TrimStart().StartsWith("{") ? Program.Parse(x) : new Dictionary<string, object>(); }
  }
  static int GiveG(Dictionary<string, object> r) { string e = Program.Str(r, "error"); if (e != "") return Bad(e, Program.Str(r, "error_description")); r["ev"] = "done"; Program.Say(r); return 0; }
  static int Google(Dictionary<string, object> c, string op) {
      string id = Program.Str(c, "client"), sec = Program.Str(c, "secret"), who = "client_id=" + E(id) + (sec == "" ? "" : "&client_secret=" + E(sec));
      if (op == "g-refresh") return GiveG(Post(GToken, who + "&grant_type=refresh_token&refresh_token=" + E(Program.Str(c, "refresh"))));
      if (op == "g-revoke") return GiveG(Post(GRevoke, "token=" + E(Program.Str(c, "refresh"))));
      string ver = Rnd() + Rnd(), state = Rnd(), chal; using (System.Security.Cryptography.SHA256 h = System.Security.Cryptography.SHA256.Create()) chal = Convert.ToBase64String(h.ComputeHash(Encoding.ASCII.GetBytes(ver))).TrimEnd('=').Replace('+', '-').Replace('/', '_');
      System.Net.Sockets.TcpListener l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0); l.Start(); string back = "http://127.0.0.1:" + ((System.Net.IPEndPoint)l.LocalEndpoint).Port;
      string url = GPage + "?response_type=code&access_type=offline&prompt=" + "consent" + "&client_id=" + E(id) + "&redirect_uri=" + E(back) + "&scope=" + E(Program.Str(c, "scope")) + "&state=" + state + "&code_challenge=" + chal + "&code_challenge_method=S256" + (Program.Str(c, "hint") == "" ? "" : "&login_hint=" + E(Program.Str(c, "hint")));
#if TEST
      Program.Say(O("ev", "url", "url", url));
#else
      Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); Program.Say(O("ev", "open"));
#endif
      DateTime end = DateTime.UtcNow.AddMinutes(5); string code = "", err = "";
      while (code == "" && err == "") {
        if (DateTime.UtcNow > end) { err = "timeout"; break; } if (!l.Pending()) { Thread.Sleep(100); continue; }
        using (System.Net.Sockets.TcpClient k = l.AcceptTcpClient()) try {
          k.ReceiveTimeout = 3000; Stream s = k.GetStream(); StringBuilder q = new StringBuilder(); int b; while (q.Length < 8192 && (b = s.ReadByte()) >= 0 && b != 10) q.Append((char)b);
          string[] p = q.ToString().Split(' '); Dictionary<string, string> v = new Dictionary<string, string>(); int i = p.Length > 1 ? p[1].IndexOf('?') : -1;
          if (i >= 0) foreach (string x in p[1].Substring(i + 1).Split('&')) { int j = x.IndexOf('='); if (j > 0) v[x.Substring(0, j)] = Uri.UnescapeDataString(x.Substring(j + 1).Replace('+', ' ')); }
          bool ok = p[0] == "GET" && v.ContainsKey("state") && v["state"] == state; if (ok) { if (v.ContainsKey("code")) code = v["code"]; else err = v.ContainsKey("error") ? v["error"] : "error"; }
          byte[] o = Encoding.UTF8.GetBytes("<!DOCTYPE html><html lang=ja><meta charset=utf-8><title>おまかせボタン</title><body style='font:20px/1.7 sans-serif;padding:40px'><p>" + (!ok ? "このページは使えません。" : code != "" ? "許可の手続きが終わりました。このタブを閉じて、おまかせボタンに戻ってください。" : "許可しませんでした。このタブは閉じてかまいません。") + "</p></body></html>");
          byte[] hd = Encoding.ASCII.GetBytes("HTTP/1.1 " + (ok ? "200 OK" : "400 Bad Request") + "\r\nContent-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nContent-Length: " + o.Length + "\r\nConnection: close\r\n\r\n"); s.Write(hd, 0, hd.Length); s.Write(o, 0, o.Length); s.Flush();
        } catch (IOException) { }
      }
      l.Stop(); if (err != "") { Program.Say(O("ev", "error", "code", err, "text", "")); return 1; }
      return GiveG(Post(GToken, who + "&grant_type=authorization_code&code=" + E(code) + "&code_verifier=" + ver + "&redirect_uri=" + E(back)));
  }
  public static int Run() {
    try {
      Dictionary<string, object> c = Program.Parse(new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false)).ReadLine()); if (Program.Str(c, "op").StartsWith("g-")) return Google(c, Program.Str(c, "op")); string key = Program.Str(c, "key"), page = Program.Str(c, "page");
      if (Program.Str(c, "op") == "refresh") return Give(key, Program.Str(c, "refresh"), "");
      System.Net.Sockets.TcpListener l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 47821), l6 = null; // いつも同じ番号なら、ブラウザの「常に許可」が次も効く
      try { l.Start(); } catch { l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0); l.Start(); } int port = ((System.Net.IPEndPoint)l.LocalEndpoint).Port;
      try { l6 = new System.Net.Sockets.TcpListener(System.Net.IPAddress.IPv6Loopback, port); l6.Start(); } catch { l6 = null; }
      string path = "/" + Rnd(), host = "localhost:" + port, url = "http://" + host + path;
#if TEST
      Program.Say(O("ev", "url", "url", url));
#else
      Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); Program.Say(O("ev", "open", "url", url)); Front("おまかせボタン ログイン");
#endif
      DateTime end = DateTime.UtcNow.AddMinutes(5); string got = "", access = "";
      while (got == "") {
        if (DateTime.UtcNow > end) return Bad("timeout", ""); System.Net.Sockets.TcpListener w = l.Pending() ? l : l6 != null && l6.Pending() ? l6 : null; if (w == null) { Thread.Sleep(50); continue; }
        using (System.Net.Sockets.TcpClient k = w.AcceptTcpClient()) try {
          k.ReceiveTimeout = 2000; k.SendTimeout = 5000; Stream s = k.GetStream(); MemoryStream hd = new MemoryStream(); int e = 0;
          while (e < 4) { int b = s.ReadByte(); if (b < 0 || hd.Length > 16384) throw new IOException(); hd.WriteByte((byte)b); e = (b == (e % 2 == 0 ? 13 : 10)) ? e + 1 : (b == 13 ? 1 : 0); }
          string[] ls = Encoding.ASCII.GetString(hd.ToArray()).Split(new[] { "\r\n" }, StringSplitOptions.None), q = ls[0].Split(' '); int len = 0; string h = "", from = "";
          foreach (string x in ls) { int i = x.IndexOf(':'); if (i < 0) continue; string n = x.Substring(0, i).ToLowerInvariant(), v = x.Substring(i + 1).Trim(); if (n == "content-length") int.TryParse(v, out len); else if (n == "host") h = v; else if (n == "origin") from = v; }
          if (q.Length < 2 || h != host) { Reply(s, "403 Forbidden", "text/plain", "no"); continue; }
          if (q[0] == "GET" && q[1] == path) { Reply(s, "200 OK", "text/html", page); continue; }
          if (q[0] != "POST" || q[1] != path + "/done" || from != "http://" + host || len <= 0 || len > 65536) { Reply(s, "404 Not Found", "text/plain", "no"); continue; }
          byte[] body = new byte[len]; int g = 0; while (g < len) { int n = s.Read(body, g, len - g); if (n <= 0) throw new IOException(); g += n; }
          Dictionary<string, object> m = Program.Parse(Encoding.UTF8.GetString(body)); access = Program.Str(m, "access"); got = Program.Str(m, "refresh"); Reply(s, "200 OK", "application/json", "{}");
        } catch (IOException) { } catch (ArgumentException) { }
      }
      l.Stop(); if (l6 != null) l6.Stop(); return Give(key, got, access);
    } catch (Exception e) { return Bad("failed", e.Message); }
  }
}
