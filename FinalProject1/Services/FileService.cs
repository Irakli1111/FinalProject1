using System.Text.Json;

namespace FinalProject1.Services;

internal class FileService<T>
{
    private readonly string FilePath;

    public FileService(string filePath)
    {
        this.FilePath = filePath;
    }

    public void Save(List<T> data)
    {
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(FilePath, json);
    }

    public List<T> Load()
    {
        if (!File.Exists(FilePath))
        return new List<T>();

        string json = File.ReadAllText(FilePath);

        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    public async Task SaveAsync(List<T> data)
    {
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });

        await File.WriteAllTextAsync(FilePath, json);
    }

    public async Task<List<T>> LoadAsync()
    {
        if (!File.Exists(FilePath))

        return new List<T>();

        string json = await File.ReadAllTextAsync(FilePath);

        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }
}
