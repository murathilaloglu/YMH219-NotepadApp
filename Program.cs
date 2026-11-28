using System.Drawing.Imaging;

namespace YMH219_NotepadApp;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--screenshots")
        {
            GenerateScreenshots();
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private static void GenerateScreenshots()
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        string folder = Path.Combine(root, "screenshots");
        Directory.CreateDirectory(folder);
        Render(Path.Combine(folder, "not-duzenleme.png"), false);
        Render(Path.Combine(folder, "not-kaydedildi.png"), true);
    }

    private static void Render(string path, bool saved)
    {
        using var bitmap = new Bitmap(1060, 680);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.FromArgb(245, 247, 250));
        using (var titleBrush = new SolidBrush(Color.FromArgb(31, 45, 61))) g.FillRectangle(titleBrush, 0, 0, 1060, 78);
        using var titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
        using var subtitleFont = new Font("Segoe UI", 9);
        using var regular = new Font("Segoe UI", 10);
        using var smallBold = new Font("Segoe UI", 9, FontStyle.Bold);
        g.DrawString("NOT DEFTERİ", titleFont, Brushes.White, 24, 9);
        g.DrawString("Notlarını düzenle · otomatik olarak güvenle sakla", subtitleFont, new SolidBrush(Color.FromArgb(190, 205, 220)), 26, 48);
        g.FillRectangle(Brushes.White, 0, 78, 1060, 56);
        string[] buttons = { "＋ Yeni Not", "Kaydet", "Sil", "TXT Dışa Aktar" };
        Color[] colors = { Color.FromArgb(36, 132, 232), Color.FromArgb(34, 151, 105), Color.FromArgb(203, 72, 78), Color.FromArgb(92, 104, 120) };
        int[] widths = { 105, 105, 105, 135 };
        int x = 18;
        for (int i = 0; i < buttons.Length; i++)
        {
            using var brush = new SolidBrush(colors[i]);
            g.FillRectangle(brush, x, 89, widths[i], 34);
            g.DrawString(buttons[i], smallBold, Brushes.White, x + 8, 97);
            x += widths[i] + 10;
        }
        g.FillRectangle(Brushes.White, 16, 150, 292, 475);
        g.DrawString("NOTLARIM", smallBold, new SolidBrush(Color.FromArgb(95, 108, 124)), 34, 170);
        string[] notes = { "Haftalık plan", "Proje fikirleri", "Alışveriş listesi" };
        string[] dates = { "28.11.2026 18:45", "27.11.2026 21:12", "26.11.2026 10:08" };
        for (int i = 0; i < notes.Length; i++)
        {
            int y = 215 + i * 62;
            if (i == 0) using (var selected = new SolidBrush(Color.FromArgb(231, 241, 253))) g.FillRectangle(selected, 26, y - 8, 270, 54);
            g.DrawString(notes[i], regular, new SolidBrush(Color.FromArgb(39, 50, 64)), 38, y);
            g.DrawString(dates[i], new Font("Segoe UI", 8), new SolidBrush(Color.FromArgb(110, 122, 138)), 38, y + 22);
        }
        g.FillRectangle(Brushes.White, 324, 150, 720, 475);
        g.DrawString("Haftalık plan", new Font("Segoe UI", 18, FontStyle.Bold), new SolidBrush(Color.FromArgb(31, 45, 61)), 354, 177);
        string[] body = { "Pazartesi", "• Proje gereksinimlerini gözden geçir", "• Not defteri arayüzünü tamamla", "", "Salı", "• JSON kaydetme akışını dene", "• README ve ekran görüntülerini hazırla", "", "Fikirler ve hatırlatmalar burada..." };
        for (int i = 0; i < body.Length; i++) g.DrawString(body[i], regular, new SolidBrush(Color.FromArgb(60, 70, 82)), 356, 230 + i * 28);
        g.DrawString("Oluşturuldu: 28.11.2026 18:30     ·     Son düzenleme: 28.11.2026 18:45", subtitleFont, new SolidBrush(Color.FromArgb(110, 122, 138)), 354, 590);
        using (var footerBrush = new SolidBrush(Color.FromArgb(239, 242, 246))) g.FillRectangle(footerBrush, 0, 650, 1060, 30);
        g.DrawString(saved ? "‘Haftalık plan’ kaydedildi · 18:45:02" : "Düzenleniyor · Haftalık plan", subtitleFont, new SolidBrush(Color.FromArgb(65, 78, 92)), 12, 657);
        bitmap.Save(path, ImageFormat.Png);
    }
}
