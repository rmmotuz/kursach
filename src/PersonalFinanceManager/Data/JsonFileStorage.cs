using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using PersonalFinanceManager.Interfaces;

namespace PersonalFinanceManager.Data;

public class JsonFileStorage<T> : IDataStorage<T> where T : new()
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;

    public JsonFileStorage(string filePath)
    {
        _filePath = filePath;
    }

    public T Load()
    {
        if (!File.Exists(_filePath))
        {
            return new T();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new T();
            }

            return JsonSerializer.Deserialize<T>(json, Options) ?? new T();
        }
        catch (JsonException ex)
        {
            throw new DataStorageException($"Файл {_filePath} пошкоджений або має неправильний формат JSON.", ex);
        }
        catch (IOException ex)
        {
            throw new DataStorageException($"Не вдалося прочитати файл {_filePath}.", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new DataStorageException($"Немає доступу до файлу {_filePath}.", ex);
        }
    }

    public void Save(T data)
    {
        try
        {
            string? folder = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(_filePath, json);
        }
        catch (IOException ex)
        {
            throw new DataStorageException($"Не вдалося записати файл {_filePath}.", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new DataStorageException($"Немає доступу для запису у файл {_filePath}.", ex);
        }
    }
}
