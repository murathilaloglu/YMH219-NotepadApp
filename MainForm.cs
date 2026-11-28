using System.ComponentModel;
using System.Text;
using System.Text.Json;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;

namespace YMH219_NotepadApp;

public sealed class MainForm : Form
{
    private readonly NoteStorageService _storage = new();
    private readonly BindingList<Note> _notes = new();
    private readonly ListBox _noteList = new();
    private readonly TextBox _title = new();
    private readonly RichTextBox _content = new();
    private readonly Label _status = new();
    private readonly Label _dates = new();
    private ToolStripStatusLabel? _statusItem;
    private bool _loading;

    public MainForm()
    {
        Text = "YMH219 · Not Defteri";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(880, 560);
        ClientSize = new Size(1060, 680);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);
        BuildUi();
        LoadNotes();
        FormClosing += (_, _) => TrySave();
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Color.FromArgb(31, 45, 61), Padding = new Padding(24, 12, 24, 10) };
        header.Controls.Add(new Label { Text = "NOT DEFTERİ", ForeColor = Color.White, Font = new Font("Segoe UI", 18, FontStyle.Bold), Dock = DockStyle.Top, Height = 36 });
        header.Controls.Add(new Label { Text = "Notlarını düzenle · otomatik olarak güvenle sakla", ForeColor = Color.FromArgb(190, 205, 220), Dock = DockStyle.Bottom, Height = 22 });
        Controls.Add(header);

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White, Padding = new Padding(18, 10, 10, 6), WrapContents = false };
        AddButton(toolbar, "＋ Yeni Not", Color.FromArgb(36, 132, 232), NewNote);
        AddButton(toolbar, "Kaydet", Color.FromArgb(34, 151, 105), SaveCurrent);
        AddButton(toolbar, "Sil", Color.FromArgb(203, 72, 78), DeleteCurrent);
        AddButton(toolbar, "TXT Dışa Aktar", Color.FromArgb(92, 104, 120), ExportCurrent);
        Controls.Add(toolbar);

        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 310, Panel1MinSize = 230, Panel2MinSize = 400, BackColor = Color.FromArgb(245, 247, 250), Padding = new Padding(14) };
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Color.White };
        left.Controls.Add(new Label { Text = "NOTLARIM", Dock = DockStyle.Top, Height = 34, ForeColor = Color.FromArgb(95, 108, 124), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
        _noteList.Dock = DockStyle.Fill;
        _noteList.BorderStyle = BorderStyle.None;
        _noteList.IntegralHeight = false;
        _noteList.Font = new Font("Segoe UI", 10);
        _noteList.SelectedIndexChanged += (_, _) => SelectNote();
        left.Controls.Add(_noteList);
        split.Panel1.Controls.Add(left);

        var editor = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24), BackColor = Color.White };
        _dates.Dock = DockStyle.Bottom;
        _dates.Height = 36;
        _dates.ForeColor = Color.FromArgb(110, 122, 138);
        _dates.Font = new Font("Segoe UI", 9);
        _title.Dock = DockStyle.Top;
        _title.Height = 42;
        _title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        _title.BorderStyle = BorderStyle.None;
        _title.PlaceholderText = "Not başlığı";
        _content.Dock = DockStyle.Fill;
        _content.BorderStyle = BorderStyle.None;
        _content.Font = new Font("Segoe UI", 11);
        _content.AcceptsTab = true;
        _content.WordWrap = true;
        editor.Controls.Add(_content);
        editor.Controls.Add(_title);
        editor.Controls.Add(_dates);
        split.Panel2.Controls.Add(editor);
        Controls.Add(split);

        var footer = new StatusStrip();
        _statusItem = new ToolStripStatusLabel { Text = $"Hazır · {Path.GetFileName(_storage.StoragePath)}", Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        footer.Items.Add(_statusItem);
        footer.Dock = DockStyle.Bottom;
        Controls.Add(footer);
        header.BringToFront();
    }

    private static void AddButton(FlowLayoutPanel panel, string text, Color color, EventHandler action)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), Margin = new Padding(0, 0, 10, 0), Padding = new Padding(10, 0, 10, 0) };
        button.FlatAppearance.BorderSize = 0;
        button.Click += action;
        panel.Controls.Add(button);
    }

    private void LoadNotes()
    {
        try
        {
            _loading = true;
            _notes.Clear();
            foreach (var note in _storage.Load().OrderByDescending(n => n.UpdatedAt)) _notes.Add(note);
            RefreshList();
            if (_notes.Count > 0) _noteList.SelectedIndex = 0;
            else ClearEditor();
            SetStatus($"{_notes.Count} not yüklendi · {_storage.StoragePath}");
        }
        catch (JsonException ex)
        {
            SetStatus("Not dosyası bozuk; mevcut dosya korunuyor.");
            MessageBox.Show($"Notlar JSON dosyasından okunamadı. Dosyanızı kontrol edip yeniden deneyin.\n\n{ex.Message}", "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (IOException ex)
        {
            SetStatus("Notlar yüklenemedi.");
            MessageBox.Show($"Not dosyası okunamadı:\n{ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { _loading = false; }
    }

    private void TrySave()
    {
        try
        {
            _storage.Save(_notes.ToList());
            SetStatus($"Kaydedildi · {DateTime.Now:HH:mm:ss}");
        }
        catch (IOException ex)
        {
            SetStatus("Kaydetme başarısız.");
            MessageBox.Show($"Notlar kaydedilemedi:\n{ex.Message}", "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (UnauthorizedAccessException ex)
        {
            SetStatus("Kaydetme izni yok.");
            MessageBox.Show($"Not dosyasına yazma izni yok:\n{ex.Message}", "Erişim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void NewNote(object? sender, EventArgs e)
    {
        _loading = true;
        _noteList.ClearSelected();
        ClearEditor();
        _title.Focus();
        _loading = false;
        SetStatus("Yeni not · başlık ve içerik girin, Kaydet'e basın.");
    }

    private void SaveCurrent(object? sender, EventArgs e)
    {
        string title = _title.Text.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Lütfen not için bir başlık girin.", "Başlık Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _title.Focus();
            return;
        }

        Note? note = _noteList.SelectedItem as Note;
        if (note == null)
        {
            note = new Note { Title = title, Content = _content.Text };
            _notes.Insert(0, note);
        }
        else
        {
            note.Title = title;
            note.Content = _content.Text;
            note.UpdatedAt = DateTime.Now;
        }
        try
        {
            _storage.Save(_notes.ToList());
            RefreshList(note);
            SetStatus($"‘{note.Title}’ kaydedildi · {note.UpdatedAt:HH:mm:ss}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Not kaydedilemedi. Düzenlemeniz ekranda korunuyor.\n\n{ex.Message}", "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Kaydetme başarısız · düzenlemeniz korunuyor.");
        }
    }

    private void DeleteCurrent(object? sender, EventArgs e)
    {
        if (_noteList.SelectedItem is not Note note) return;
        if (MessageBox.Show($"‘{note.Title}’ notu silinsin mi?", "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _notes.Remove(note);
        TrySave();
        RefreshList();
        if (_notes.Count > 0) _noteList.SelectedIndex = 0; else ClearEditor();
    }

    private void ExportCurrent(object? sender, EventArgs e)
    {
        string title = _title.Text.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Dışa aktarmak için önce bir not açın veya başlık girin.", "Not Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new SaveFileDialog { Filter = "Metin dosyası (*.txt)|*.txt", FileName = $"{SafeFileName(title)}.txt", Title = "Notu TXT Olarak Dışa Aktar" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            string text = $"{title}{Environment.NewLine}{new string('=', Math.Min(title.Length, 60))}{Environment.NewLine}{Environment.NewLine}{_content.Text}{Environment.NewLine}{Environment.NewLine}Oluşturuldu: {_dates.Text}{Environment.NewLine}Dışa aktarıldı: {DateTime.Now:dd.MM.yyyy HH:mm}";
            File.WriteAllText(dialog.FileName, text, Encoding.UTF8);
            SetStatus($"TXT dışa aktarıldı · {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"TXT dosyası yazılamadı:\n{ex.Message}", "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SelectNote()
    {
        if (_loading || _noteList.SelectedItem is not Note note) return;
        _title.Text = note.Title;
        _content.Text = note.Content;
        _dates.Text = $"Oluşturuldu: {note.CreatedAt:dd.MM.yyyy HH:mm}     ·     Son düzenleme: {note.UpdatedAt:dd.MM.yyyy HH:mm}";
        SetStatus($"Düzenleniyor · {note.Title}");
    }

    private void ClearEditor()
    {
        _title.Clear();
        _content.Clear();
        _dates.Text = "Yeni not";
    }

    private void RefreshList(Note? select = null)
    {
        _loading = true;
        _noteList.BeginUpdate();
        _noteList.Items.Clear();
        foreach (var note in _notes.OrderByDescending(n => n.UpdatedAt)) _noteList.Items.Add(note);
        if (select != null) _noteList.SelectedItem = select;
        _noteList.EndUpdate();
        _loading = false;
        if (select != null) SelectNote();
    }

    private static string SafeFileName(string value)
    {
        foreach (char invalid in Path.GetInvalidFileNameChars()) value = value.Replace(invalid, '_');
        return string.IsNullOrWhiteSpace(value) ? "Not" : value;
    }

    private void SetStatus(string text)
    {
        if (_statusItem != null) _statusItem.Text = text;
    }
}
