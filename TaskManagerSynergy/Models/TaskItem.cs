

namespace TaskManagerSynergy.Models;
// Основная модель задачи в ИТ-проекте
public class TaskItem
{
    
    public int Id { get; set; }                    // Уникальный идентификатор задачи
    private static int _nextId = 1;
    public string Title { get; set; } = string.Empty;        // Название задачи
    public string Description { get; set; } = string.Empty;  // Подробное описание
    public string Assignee { get; set; } = "Не назначен";    // Исполнитель задачи
    public DateTime DueDate { get; set; }                    // Срок выполнения
    public int Priority { get; set; } = 1;                   // Приоритет: 1-низкий, 2-средний, 3-высокий
    public string Status { get; set; } = "ToDo";             // Статус: ToDo, InProgress, Done

   
    public override string ToString()
    {
        string priorityStr = Priority switch
        {
            3 => "Высокий",
            2 => "Средний",
            _ => "Низкий"
        };

        return $"[{Status}] {Title} | Исполнитель: {Assignee} | До: {DueDate:dd.MM.yyyy HH:mm} | {priorityStr}";
    }
    // Метод для установки следующего ID
  

    public static int GetNextId()
    {
        return _nextId++;
    }

    public static void SetNextId(int id)
    {
        _nextId = id;
    }
}