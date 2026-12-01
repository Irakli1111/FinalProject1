using FinalProject1.UsersInterface;
using System.Text.Json;

namespace FinalProject1.Services;

internal class FileService<T> : FileInterface<T>
{
    /// <summary>
    /// The path to the file.
    /// </summary>
    private readonly string FilePath;

    /// <summary>
    /// The JSON serializer options used when serializing output.
    /// </summary>
    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true
    };
    /// <summary>
    /// Initializes a file service using a file in the project's data folder.
    /// </summary>
    /// <param name="fileName">The name of the file to use.</param>
    /// <exception cref="DirectoryNotFoundException">Thrown when the project folder cannot be found.</exception>
    public FileService(string fileName)
    {
        string projectFolder = AppContext.BaseDirectory;
        DirectoryInfo? directory = new(projectFolder);

        while (directory != null &&
               !File.Exists(Path.Combine(
                   directory.FullName, "FinalProject1.csproj")))
        {
            directory = directory.Parent;
        }

        if (directory == null)
            throw new DirectoryNotFoundException(
                "Project folder not found!");

        string dataFolder = Path.Combine(
            directory.FullName, "Data");

        Directory.CreateDirectory(dataFolder);

        FilePath = Path.Combine(dataFolder, fileName);

        Console.WriteLine("Using JSON: " + FilePath);
    }
    /// <summary>
    /// Serializes the specified data and writes it to the configured file.
    /// </summary>
    /// <param name="data">The data to serialize and save.</param>
    public void Save(List<T> data)
    {
        string json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(FilePath, json);
    }
    /// <summary>
    /// Loads the JSON file and deserializes it into a list.
    /// </summary>
    /// <returns>A list of deserialized items, or an empty list when the file is missing, contains only whitespace, or
    /// deserializes to null.</returns>
    public List<T> Load()
    {
        if (!File.Exists(FilePath))
            return new List<T>();

        string json = File.ReadAllText(FilePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        return JsonSerializer.Deserialize<List<T>>(
            json, options) ?? new List<T>();
    }
    /// <summary>
    /// Serializes the supplied data and writes it asynchronously to the configured file.
    /// </summary>
    /// <param name="data">The data to serialize and save.</param>
    /// <returns>A task that represents the asynchronous save operation.</returns>
    public async Task SaveAsync(List<T> data)
    {
        string json = JsonSerializer.Serialize<List<T>>(data, options);

        await File.WriteAllTextAsync(FilePath, json);
    }
    /// <summary>
    /// Asynchronously loads and deserializes a list of items from the configured file.
    /// </summary>
    /// <remarks>The file is read using its configured file path.</remarks>
    /// <returns>A task that represents the asynchronous operation. The task result contains the deserialized items, or an empty
    /// list when the file is missing, empty, or cannot be deserialized.</returns>
    public async Task<List<T>> LoadAsync()
    {
        if (!File.Exists(FilePath))
            return new List<T>();

        string json = await File.ReadAllTextAsync(FilePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<T>();

        return JsonSerializer.Deserialize<List<T>>(
            json, options) ?? new List<T>();
    }
}
