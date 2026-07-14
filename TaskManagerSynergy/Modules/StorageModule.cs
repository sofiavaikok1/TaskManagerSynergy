using System.Text.Json;
using TaskManagerSynergy.Models;
namespace TaskManagerSynergy.Modules;

// Модуль хранения информации в формате JSON
public class StorageModule
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    // Конструктор - по умолчанию файл называется tasks.json
    public StorageModule(string filePath = "tasks.json")
    {
        _filePath = filePath;
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,     
            PropertyNameCaseInsensitive = true
        };
    }

    // Загрузка задач из файла
    public List<TaskItem> LoadTasks()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                Console.WriteLine($"Файл {_filePath} не найден. Создаём новый пустой список задач.");
                return new List<TaskItem>();
            }

            string json = File.ReadAllText(_filePath);
            var tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, _jsonOptions);
            return tasks ?? new List<TaskItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке задач: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    // Сохранение задач в файл
    public void SaveTasks(List<TaskItem> tasks)
    {
        try
        {
            string json = JsonSerializer.Serialize(tasks, _jsonOptions);
            File.WriteAllText(_filePath, json);
            Console.WriteLine($"Задачи успешно сохранены в файл {_filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при сохранении задач: {ex.Message}");
        }
    }
}