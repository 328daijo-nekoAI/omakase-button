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
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int t, uint f);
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

  [MTAThread] static int Main() {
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

  static void Do(string cmd, Dictionary<string, object> m, Dictionary<string, object> res) {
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
  static void SetRegion(string side, string display, bool show) {
    Screen sc = display.Length == 0 ? Screen.PrimaryScreen : null;
    if (sc == null) foreach (Screen q in Screen.AllScreens) if (q.DeviceName == display) sc = q;
    if (sc == null) throw No("選んだ画面がつながっていません。画面を選び直してください");
    Rectangle a = sc.WorkingArea; int half = a.Width / 2;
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
          v.SetValue(want); if (!back) try { el.SetFocus(); } catch { }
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
    for (int i = 0; i < 40; i++) {
      Thread.Sleep(200);
      foreach (IntPtr h in Tops()) if (!before.Contains(h) && !Blocked(h) && Rect(h).Width > 200) { Thread.Sleep(500); Fit(h, true); if (back && prev != IntPtr.Zero) N.SetForegroundWindow(prev); res["window"] = Title(h); return; }
    }
    res["window"] = null;
  }
  static void Bring(string title, Dictionary<string, object> res) {
    if (title.Trim().Length == 0) throw No("窓の名前がありません");
    foreach (IntPtr h in Tops()) if (!Blocked(h) && Title(h).IndexOf(title, StringComparison.CurrentCultureIgnoreCase) >= 0) { Fit(h, false); res["window"] = Title(h); return; }
    throw No("その窓は見つかりません");
  }
}
