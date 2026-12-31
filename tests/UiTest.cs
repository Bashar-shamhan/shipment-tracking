using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

// UI test for the shipment-tracking WinForms app (BLL/DAL already covered by SmokeTest).
// Drives the real application window by window via UI Automation:
// login (wrong + correct), add shipment (with and without GPS coords),
// track, view-all + update location, search, map (no-coords + with-coords), logout.
// Exit code 0 = all checks passed. C# 5 compatible (compiled with the .NET Framework csc.exe).
class UiTest
{
    static Process app;

    static int Main(string[] args)
    {
        if (args.Length == 0) { Console.WriteLine("UI TEST FAILED: exe path argument missing"); return 1; }
        try
        {
            app = Process.Start(args[0]);
            DismissForeignDialogs();

            AutomationElement login = WaitForWindow("Form1", 20);
            Check(login != null, "login window opened");
            SaveScreenshot(login, "tests\\demo-01-login.png");

            // wrong password first
            SetText(FindById(login, "textBox1"), "admin");
            SetText(FindById(login, "textBox2"), "wrong");
            Click(FindById(login, "button1"));
            string msg = WaitForDialogText(30);
            Check(msg.Contains("غير صحيحة"), "wrong password shows error");
            DismissDialog();
            Check(WaitForWindow("Form1", 5) != null, "login window still open after failed login");

            // correct login
            SetText(FindById(login, "textBox1"), "admin");
            SetText(FindById(login, "textBox2"), "admin123");
            Click(FindById(login, "button1"));
            msg = WaitForDialogText(30);
            Check(msg.Contains("تم تسجيل الدخول"), "login success message");
            DismissDialog();

            AutomationElement menu = WaitForWindow("control", 15);
            Check(menu != null, "main menu opened");
            SaveScreenshot(menu, "tests\\demo-02-menu.png");

            // add shipment A (with coords)
            Click(FindById(menu, "bhju"));
            AutomationElement add = WaitForWindow("AddShipmentForm", 15);
            Check(add != null, "add form opened");
            SetText(FindById(add, "txtSender"), "اختبار واجهة");
            SetText(FindById(add, "txtReceiver"), "مستلم واجهة");
            SetText(FindById(add, "txtCurrentLocation"), "صنعاء");
            SetText(FindById(add, "txtShipmentDate"), "2026-12-31");
            SetText(FindById(add, "txtLatitude"), "15.3694");
            SetText(FindById(add, "txtLongitude"), "44.1910");
            SetText(FindById(add, "comboBoxStatus"), "جديد");
            SaveScreenshot(add, "tests\\demo-03-add.png");
            Click(FindById(add, "btnSaveShipment"));
            msg = WaitForDialogText(10);
            Check(msg.Contains("تم حفظ الشحنة بنجاح"), "add shipment A saved");
            int idA = ParseId(msg);
            Check(idA > 0, "add shipment A id = " + idA);
            DismissDialog();

            // add shipment B (empty coords - the old crash case)
            SetText(FindById(add, "txtSender"), "اختبار بلا إحداثيات");
            SetText(FindById(add, "txtReceiver"), "مستلم ب");
            SetText(FindById(add, "txtCurrentLocation"), "حجة");
            SetText(FindById(add, "txtShipmentDate"), "2026-12-31");
            SetText(FindById(add, "txtLatitude"), "");
            SetText(FindById(add, "txtLongitude"), "");
            SetText(FindById(add, "comboBoxStatus"), "في الطريق");
            Click(FindById(add, "btnSaveShipment"));
            msg = WaitForDialogText(10);
            Check(msg.Contains("تم حفظ الشحنة بنجاح"), "add shipment B (empty coords) saved");
            int idB = ParseId(msg);
            Check(idB > idA, "add shipment B id = " + idB);
            DismissDialog();
            CloseWindow(add);

            // track A
            Click(FindById(menu, "desy"));
            AutomationElement track = WaitForWindow("FormTrackShipment", 15);
            Check(track != null, "track form opened");
            SetText(FindById(track, "txtTrackingNumber"), idA.ToString());
            Click(FindById(track, "btnTrack"));
            Thread.Sleep(2000);
            Check(GetText(FindById(track, "lblSender")).Contains("اختبار واجهة"), "track shows sender");
            Check(GetText(FindById(track, "lblStatus")).Contains("جديد"), "track shows status");
            Check(GetText(FindById(track, "lblCurrentLocation")).Contains("صنعاء"), "track shows location");
            Check(GetText(FindById(track, "lblCurrentLocation")).Contains("15.3694"), "track shows coords");
            SaveScreenshot(track, "tests\\demo-04-track.png");
            CloseWindow(track);

            // view all + update location
            Click(FindById(menu, "bfsew"));
            AutomationElement view = WaitForWindow("FormViewShipments", 15);
            Check(view != null, "view-all form opened");
            Click(FindById(view, "btnLoadShipments"));
            Thread.Sleep(2000);
            Click(FindById(view, "dataGridViewShipments"));
            SaveScreenshot(view, "tests\\demo-05-viewall.png");
            Console.WriteLine("DIAG: UIA subtree of the grid:");
            DumpTree(FindById(view, "dataGridViewShipments"), 0);
            Console.WriteLine("DIAG: view-all grid rows = " + GridRowCount(view, "dataGridViewShipments"));
            if (!WaitForGridText(view, "dataGridViewShipments", "اختبار واجهة", 10))
            {
                Console.WriteLine("DIAG: retrying load");
                Click(FindById(view, "btnLoadShipments"));
                Thread.Sleep(2000);
                Click(FindById(view, "dataGridViewShipments"));
            }
            Check(WaitForGridText(view, "dataGridViewShipments", "اختبار واجهة", 10), "view-all grid contains UI shipment");
            SetText(FindById(view, "txtTrackingNumber"), idA.ToString());
            SetText(FindById(view, "txtNewLocation"), "تعز");
            Click(FindById(view, "btnUpdateLocation"));
            msg = WaitForDialogText(10);
            Check(msg.Contains("تم تحديث الموقع الحالي بنجاح"), "update location via UI");
            DismissDialog();
            CloseWindow(view);

            // search by sender
            Click(FindById(menu, "vcsd"));
            AutomationElement search = WaitForWindow("formSerche", 15);
            Check(search != null, "search form opened");
            SetText(FindById(search, "textBox3"), "اختبار واجهة");
            Click(FindById(search, "btnSearch"));
            Thread.Sleep(2000);
            Click(FindById(search, "dataGridView1"));
            Console.WriteLine("DIAG: search grid rows = " + GridRowCount(search, "dataGridView1"));
            if (!WaitForGridText(search, "dataGridView1", "اختبار واجهة", 10))
            {
                Console.WriteLine("DIAG: retrying search");
                Click(FindById(search, "btnSearch"));
                Thread.Sleep(2000);
                Click(FindById(search, "dataGridView1"));
            }
            Check(WaitForGridText(search, "dataGridView1", "اختبار واجهة", 10), "search grid contains UI shipment");
            SaveScreenshot(search, "tests\\demo-06-search.png");
            CloseWindow(search);

            // map form: shipment B has no coords
            Click(FindById(menu, "button1"));
            AutomationElement map = WaitForWindow("fromwab", 15);
            Check(map != null, "map form opened");
            SetText(FindById(map, "textb"), idB.ToString());
            Click(FindById(map, "rtgfd"));
            msg = WaitForDialogText(10);
            Check(msg.Contains("لا توجد إحداثيات GPS"), "map form: no-coords shipment shows message");
            DismissDialog();

            // map form: shipment A has coords -> navigation attempted, no app error
            SetText(FindById(map, "textb"), idA.ToString());
            Click(FindById(map, "rtgfd"));
            Thread.Sleep(6000);
            AutomationElement dlg = FindDialog();
            if (dlg != null)
            {
                string dtext = GetDialogText(dlg);
                Check(!dtext.Contains("لا توجد إحداثيات") && !dtext.Contains("لم يتم العثور") && !dtext.Contains("خطأ"), "map form: coords shipment shows no app error (dialog was: " + dtext + ")");
                DismissDialog();
            }
            Check(WaitForWindow("fromwab", 5) != null, "map form still open after navigation");
            SaveScreenshot(map, "tests\\demo-07-map.png");
            CloseWindow(map);

            // logout
            Click(FindById(menu, "exey"));
            Check(WaitForWindow("Form1", 10) != null, "logout returns to login");

            Console.WriteLine("ALL UI TESTS PASSED");
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("UI TEST FAILED: " + ex.ToString());
            return 1;
        }
        finally
        {
            try { if (app != null && !app.HasExited) app.Kill(); } catch { }
        }
    }

    static void Check(bool cond, string name)
    {
        Console.WriteLine((cond ? "PASS: " : "FAIL: ") + name);
        if (!cond) throw new Exception("check failed: " + name);
    }

    static AutomationElement WaitForWindow(string title, int timeoutSec)
    {
        DateTime end = DateTime.Now.AddSeconds(timeoutSec);
        while (DateTime.Now < end)
        {
            AutomationElement el = AutomationElement.RootElement.FindFirst(TreeScope.Children,
                new PropertyCondition(AutomationElement.NameProperty, title));
            if (el != null) return el;
            Thread.Sleep(250);
        }
        return null;
    }

    static AutomationElement FindById(AutomationElement parent, string id)
    {
        AutomationElement el = parent.FindFirst(TreeScope.Descendants,
            new PropertyCondition(AutomationElement.AutomationIdProperty, id));
        if (el == null) throw new Exception("control not found: " + id);
        return el;
    }

    static void SetText(AutomationElement el, string text)
    {
        ValuePattern vp = (ValuePattern)el.GetCurrentPattern(ValuePattern.Pattern);
        vp.SetValue(text);
    }

    static string GetText(AutomationElement el)
    {
        return el.Current.Name ?? "";
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool SetCursorPos(int X, int Y);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, System.IntPtr dwExtraInfo);
    const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    const uint MOUSEEVENTF_LEFTUP = 0x0004;

    static void Click(AutomationElement el)
    {
        try { el.SetFocus(); } catch { }
        System.Windows.Point pt;
        if (el.TryGetClickablePoint(out pt))
        {
            SetCursorPos((int)pt.X, (int)pt.Y);
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, System.IntPtr.Zero);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, System.IntPtr.Zero);
            Thread.Sleep(300);
            return;
        }
        InvokePattern ip = (InvokePattern)el.GetCurrentPattern(InvokePattern.Pattern);
        ip.Invoke();
    }

    static AutomationElement FindDialog()
    {
        // Only dialogs owned by the app itself: the runner can show its own
        // system dialogs (e.g. a paging-file warning) that share the same
        // window class and must never be mistaken for the app's MessageBox.
        Condition cond = new AndCondition(
            new PropertyCondition(AutomationElement.ClassNameProperty, "#32770"),
            new PropertyCondition(AutomationElement.ProcessIdProperty, app.Id));
        return AutomationElement.RootElement.FindFirst(TreeScope.Descendants, cond);
    }

    static void DismissForeignDialogs()
    {
        AutomationElementCollection all = AutomationElement.RootElement.FindAll(TreeScope.Children,
            new PropertyCondition(AutomationElement.ClassNameProperty, "#32770"));
        foreach (AutomationElement d in all)
        {
            if (d.Current.ProcessId == app.Id) continue;
            AutomationElement btn = d.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.NameProperty, "OK"));
            if (btn == null)
            {
                btn = d.FindFirst(TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
            }
            if (btn != null)
            {
                try { Click(btn); } catch { }
            }
        }
        Thread.Sleep(500);
    }

    static string GetDialogText(AutomationElement dlg)
    {
        // Collect the name of every descendant element: the message text may sit
        // in a Text, Pane or other element depending on the dialog.
        string text = "";
        AutomationElementCollection all = dlg.FindAll(TreeScope.Descendants, Condition.TrueCondition);
        foreach (AutomationElement t in all)
        {
            if (!string.IsNullOrEmpty(t.Current.Name)) text += t.Current.Name + " ";
        }
        return text.Trim();
    }

    static string WaitForDialogText(int timeoutSec)
    {
        DateTime end = DateTime.Now.AddSeconds(timeoutSec);
        while (DateTime.Now < end)
        {
            AutomationElement dlg = FindDialog();
            if (dlg != null)
            {
                Thread.Sleep(500);
                string text = GetDialogText(dlg);
                Console.WriteLine("DIALOG: " + text);
                return text;
            }
            Thread.Sleep(250);
        }
        Console.WriteLine("DIAG: app exited = " + app.HasExited);
        Console.WriteLine("DIAG: Form1 present = " + (WaitForWindow("Form1", 1) != null));
        Console.WriteLine("DIAG: control present = " + (WaitForWindow("control", 1) != null));
        AutomationElementCollection all = AutomationElement.RootElement.FindAll(TreeScope.Children,
            new PropertyCondition(AutomationElement.ClassNameProperty, "#32770"));
        foreach (AutomationElement d in all)
        {
            Console.WriteLine("DIAG: #32770 window pid=" + d.Current.ProcessId + " name=" + d.Current.Name);
        }
        throw new Exception("no dialog appeared");
    }

    static void DismissDialog()
    {
        AutomationElement dlg = FindDialog();
        if (dlg == null) return;
        AutomationElement btn = dlg.FindFirst(TreeScope.Descendants,
            new PropertyCondition(AutomationElement.NameProperty, "OK"));
        if (btn == null)
        {
            btn = dlg.FindFirst(TreeScope.Descendants,
                new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
        }
        if (btn == null) throw new Exception("dialog button not found");
        Click(btn);
        Thread.Sleep(500);
    }

    static void CloseWindow(AutomationElement window)
    {
        WindowPattern wp = (WindowPattern)window.GetCurrentPattern(WindowPattern.Pattern);
        wp.Close();
        Thread.Sleep(500);
    }

    static void SaveScreenshot(AutomationElement window, string path)
    {
        // Decisive evidence: a picture of the form as a human sees it.
        System.Windows.Rect r = window.Current.BoundingRectangle;
        int x = (int)r.Left, y = (int)r.Top, w = (int)r.Width, h = (int)r.Height;
        if (w <= 0 || h <= 0) { Console.WriteLine("DIAG: screenshot skipped, window rect is empty"); return; }
        using (Bitmap bmp = new Bitmap(w, h))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(x, y, 0, 0, new Size(w, h));
            }
            bmp.Save(path, ImageFormat.Png);
        }
        Console.WriteLine("DIAG: screenshot saved to " + path);
    }

    static void DumpTree(AutomationElement el, int depth)
    {
        // Print the UIA subtree so the log shows exactly what the test can see.
        if (depth > 3) return;
        string pad = new string(' ', depth * 2);
        try
        {
            Console.WriteLine("DIAG: TREE " + pad + el.Current.ControlType.ProgrammaticName + " name=[" + el.Current.Name + "]");
        }
        catch { Console.WriteLine("DIAG: TREE " + pad + "(unreadable)"); return; }
        if (depth == 3) return;
        AutomationElementCollection kids;
        try { kids = el.FindAll(TreeScope.Children, Condition.TrueCondition); }
        catch { return; }
        int n = 0;
        foreach (AutomationElement k in kids)
        {
            if (++n > 40) { Console.WriteLine("DIAG: TREE " + pad + "... (more children)"); break; }
            DumpTree(k, depth + 1);
        }
    }

    static int GridRowCount(AutomationElement window, string gridId)
    {
        // DataGridView's GridPattern.RowCount returns 0 here and its rows are
        // ControlType.Custom (not DataItem): count the grid's direct children
        // named "Row N". Includes the empty new-row placeholder.
        AutomationElement grid = FindById(window, gridId);
        AutomationElementCollection rows = grid.FindAll(TreeScope.Children,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Custom));
        int n = 0;
        foreach (AutomationElement r in rows)
        {
            string name = "";
            try { name = r.Current.Name; } catch { }
            if (name.StartsWith("Row ")) n++;
        }
        return n;
    }

    static bool WaitForGridText(AutomationElement window, string gridId, string text, int timeoutSec)
    {
        // DataGridView's UIA row count is unreliable; the content itself is
        // the proof the grid loaded. Poll for it instead of asserting a count.
        DateTime end = DateTime.Now.AddSeconds(timeoutSec);
        while (DateTime.Now < end)
        {
            AutomationElement dlg = FindDialog();
            if (dlg != null)
            {
                string dtext = GetDialogText(dlg);
                Console.WriteLine("DIALOG: " + dtext);
                throw new Exception("unexpected dialog while waiting for grid: " + dtext);
            }
            if (GridContainsText(window, gridId, text)) return true;
            Thread.Sleep(500);
        }
        return false;
    }

    static bool GridContainsText(AutomationElement window, string gridId, string text)
    {
        // DataGridView cells are Custom elements named "SenderName Row 4" etc:
        // the NAME never holds the cell content. The content lives in the
        // cell's ValuePattern (TextPattern as fallback). Read the value.
        AutomationElement grid = FindById(window, gridId);
        AutomationElementCollection cells = grid.FindAll(TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Custom));
        foreach (AutomationElement c in cells)
        {
            try
            {
                ValuePattern vp = (ValuePattern)c.GetCurrentPattern(ValuePattern.Pattern);
                if (vp.Current.Value != null && vp.Current.Value.Contains(text)) return true;
            }
            catch { }
            try
            {
                TextPattern tp = (TextPattern)c.GetCurrentPattern(TextPattern.Pattern);
                string t = tp.DocumentRange.GetText(-1);
                if (t != null && t.Contains(text)) return true;
            }
            catch { }
            try
            {
                if (c.Current.Name != null && c.Current.Name.Contains(text)) return true;
            }
            catch { }
        }
        return false;
    }

    static int ParseId(string text)
    {
        // The collected dialog text also carries the dialog title ("نجاح") and
        // window-chrome names after the message, so the id is not at the end
        // of the string: read the number that follows "رقم التتبع:" itself.
        Match m = Regex.Match(text, @"رقم التتبع:\s*(\d+)");
        if (!m.Success) throw new Exception("no id in message: " + text);
        return int.Parse(m.Groups[1].Value);
    }
}
