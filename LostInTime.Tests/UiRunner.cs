using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LostInTime.Controls;

namespace LostInTime.Tests;

/// <summary>
/// Gerçek formları çalıştıran yardımcı sınıf. Windows Forms tek bir STA iş parçacığı istediği için
/// bütün senaryolar aynı arayüz iş parçacığında, sırayla çalışır.
/// </summary>
internal static class UiRunner
{
    private sealed record Job(Func<Task> Scenario, TaskCompletionSource<Outcome> Result);
    private sealed record Outcome(bool IsScenarioFinished, Exception? Error);

    private static readonly BlockingCollection<Job> Jobs = new();

    static UiRunner()
    {
        var thread = new Thread(UiLoop) { IsBackground = true, Name = "UI" };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }

    /// <summary>Senaryoyu çalıştırır. expectExit: senaryonun programı kapatmasını bekliyorsak true.</summary>
    public static void Run(Func<Task> scenario, bool expectExit = false)
    {
        var job = new Job(scenario, new TaskCompletionSource<Outcome>());
        Jobs.Add(job);
        Assert.True(job.Result.Task.Wait(TimeSpan.FromSeconds(120)), "Senaryo 120 saniyede bitmedi");
        Outcome outcome = job.Result.Task.Result;
        if (outcome.Error is not null)
            throw new InvalidOperationException("Arayüz hatası: " + outcome.Error, outcome.Error);
        Assert.Equal(expectExit, !outcome.IsScenarioFinished);
    }

    private static void UiLoop()
    {
        // LOSTINTIME_DPI=96 verilirse ekran ölçeklemesi yokmuş gibi (96 DPI) çalışır.
        if (Environment.GetEnvironmentVariable("LOSTINTIME_DPI") == "96")
            SetThreadDpiAwarenessContext(new IntPtr(-1)); // DPI_AWARENESS_CONTEXT_UNAWARE
        else
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        foreach (Job job in Jobs.GetConsumingEnumerable())
        {
            Exception? error = null;
            bool isFinished = false, isLoopEnded = false;
            void OnThreadException(object sender, ThreadExceptionEventArgs e) => error ??= e.Exception;

            Application.ThreadException += OnThreadException;
            var context = new WindowsFormsSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(context);
            context.Post(async _ =>
            {
                try
                {
                    await job.Scenario();
                    isFinished = true;
                }
                catch (Exception ex)
                {
                    error ??= ex;
                    isFinished = true;
                }
                // Program senaryo bitmeden kapandıysa döngü çoktan bitmiştir; sıradaki senaryoyu kapatma.
                if (!isLoopEnded)
                    Application.Exit();
            }, null);
            Application.Run();
            isLoopEnded = true;

            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
                form.Dispose();
            Application.ThreadException -= OnThreadException;
            job.Result.SetResult(new Outcome(isFinished, error));
        }
    }

    // ---------------------------------------------------------------- Formları kullanma

    /// <summary>Form açılıp tamamen görünür olana ve önceki form kapanana kadar bekler.</summary>
    public static async Task<T> WaitForm<T>() where T : Form
    {
        for (int i = 0; i < 400; i++)
        {
            Form[] forms = Application.OpenForms.Cast<Form>().ToArray();
            T? form = forms.OfType<T>().LastOrDefault(f => f.Visible && f.Opacity > 0.99);
            if (form is not null && (form.Owner is not null || forms.Count(f => f.Owner is null) == 1))
                return form;
            await Task.Delay(20);
        }
        throw new TimeoutException($"{typeof(T).Name} açılmadı. Açık formlar: " +
            string.Join(", ", Application.OpenForms.Cast<Form>().Select(f => f.GetType().Name)));
    }

    public static async Task WaitUntil(Func<bool> condition, string description, int milliseconds = 8000)
    {
        for (int waited = 0; !condition(); waited += 20)
        {
            if (waited > milliseconds)
                throw new TimeoutException(description);
            await Task.Delay(20);
        }
    }

    public static T Find<T>(Form form, string name) where T : Control =>
        (T)form.Controls.Find(name, searchAllChildren: true).Single();

    public static string TextOf(Form form, string name) => Find<Control>(form, name).Text;

    public static void Click(Form form, string buttonName) => Click(form, Find<Button>(form, buttonName));

    /// <summary>
    /// Butona basar. Buton pasif, görünmez veya başka bir kontrolün altında kalmışsa test başarısız olur.
    /// BeginInvoke gerekir: modal pencere açan bir tıklama, pencere kapanana kadar geri dönmez.
    /// </summary>
    public static void Click(Form form, Button button)
    {
        Assert.True(button.Visible && button.Enabled, $"{form.Name}.{button.Name} tıklanabilir değil");
        Point center = form.PointToClient(button.PointToScreen(new Point(button.Width / 2, button.Height / 2)));
        Control? top = form;
        Point point = center;
        while (top.GetChildAtPoint(point, GetChildAtPointSkip.Invisible) is { } child)
        {
            point = new Point(point.X - child.Left, point.Y - child.Top);
            top = child;
        }
        Assert.True(top == button, $"{button.Name} butonunun üzerini {top.Name} ({top.GetType().Name}) kapatıyor");
        form.BeginInvoke(button.PerformClick);
    }

    public static ToolStripMenuItem MenuItem(Form form, string name) =>
        (ToolStripMenuItem)Find<MenuStrip>(form, "menuStrip").Items.Find(name, searchAllChildren: true).Single();

    /// <summary>Gerçek bir tuş basışı gibi, odaktaki kontrole klavye mesajı gönderir.</summary>
    public static void PressKey(Form form, Keys key)
    {
        const int keyDown = 0x100;
        Control target = form.ActiveControl ?? form;
        PostMessage(target.Handle, keyDown, (IntPtr)(int)key, IntPtr.Zero);
    }

    /// <summary>Kontrolün verilen noktasına gerçek bir sol tık mesajı gönderir.</summary>
    public static void ClickAt(Control control, PointF location)
    {
        var position = (IntPtr)(((int)location.Y << 16) | ((int)location.X & 0xFFFF));
        PostMessage(control.Handle, 0x200, IntPtr.Zero, position);  // WM_MOUSEMOVE
        PostMessage(control.Handle, 0x201, (IntPtr)1, position);    // WM_LBUTTONDOWN
        PostMessage(control.Handle, 0x202, IntPtr.Zero, position);  // WM_LBUTTONUP
    }

    // ---------------------------------------------------------------- Yerleşim denetimi

    /// <summary>Üst kontrolünün dışına taşan kontrolleri ve sığmadığı için kesilen yazıları bulur.</summary>
    public static List<string> FindLayoutProblems(Form form)
    {
        var problems = new List<string>();
        Check(form);
        return problems;

        void Check(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (!control.Visible)
                    continue;
                string name = $"{form.Name}[{form.ClientSize.Width}x{form.ClientSize.Height}].{control.Name}" +
                              $"({control.GetType().Name})";
                if (!parent.ClientRectangle.Contains(control.Bounds) && control.Dock == DockStyle.None)
                    problems.Add($"{name} dışarı taşıyor: {control.Bounds}, alan {parent.ClientSize}");
                if (control is Label { AutoSize: false } or Label { AutoEllipsis: true } && control.Text != "")
                    CheckText(name, control);
                if (control is not (DataGridView or NeonTextBox))
                    Check(control);
            }
        }

        void CheckText(string name, Control label)
        {
            Size needed = TextRenderer.MeasureText(label.Text, label.Font,
                new Size(label.ClientSize.Width, int.MaxValue), TextFormatFlags.WordBreak);
            if (needed.Height > label.ClientSize.Height + 2 || needed.Width > label.ClientSize.Width + 2)
                problems.Add($"{name} yazısı sığmıyor: gereken {needed}, var olan {label.ClientSize}, \"{label.Text}\"");
        }
    }

    // ---------------------------------------------------------------- Ekran görüntüsü

    /// <summary>
    /// LOSTINTIME_SCREENSHOTS ortam değişkeni bir klasör gösteriyorsa formun görüntüsünü oraya kaydeder.
    /// </summary>
    public static async Task Capture(Form form, string name)
    {
        string? folder = Environment.GetEnvironmentVariable("LOSTINTIME_SCREENSHOTS");
        if (string.IsNullOrEmpty(folder))
            return;
        await Task.Delay(350); // geçiş animasyonları bitsin
        Directory.CreateDirectory(folder);
        using var bitmap = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            IntPtr hdc = g.GetHdc();
            PrintWindow(form.Handle, hdc, 1 | 2); // yalnızca istemci alanı, tam içerik
            g.ReleaseHdc(hdc);
        }
        bitmap.Save(Path.Combine(folder, name + ".png"), ImageFormat.Png);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

    [DllImport("user32.dll")]
    private static extern bool PrintWindow(IntPtr window, IntPtr hdc, uint flags);

    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);
}
