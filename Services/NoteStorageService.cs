using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

public sealed class NoteStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    public string StoragePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-NotepadApp", "notes.json");

    public List<Note> Load()
    {
        if (!File.Exists(StoragePath)) return new List<Note>();
        string json = File.ReadAllText(StoragePath);
        return JsonSerializer.Deserialize<List<Note>>(json, JsonOptions) ?? new List<Note>();
    }

    public void Save(IReadOnlyCollection<Note> notes)
    {
        string? directory = Path.GetDirectoryName(StoragePath);
        if (string.IsNullOrEmpty(directory)) throw new IOException("Not dosyası için klasör yolu belirlenemedi.");
        Directory.CreateDirectory(directory);
        string json = JsonSerializer.Serialize(notes, JsonOptions);
        string temporaryPath = StoragePath + ".tmp";
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, StoragePath, overwrite: true);
    }
}
