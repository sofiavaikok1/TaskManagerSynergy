using TaskManagerSynergy.Models;

namespace TaskManagerSynergy.Modules;

// Модуль ввода данных (работа с пользователем через консоль)
public static class InputModule
{
    // Создание новой задачи
    public static TaskItem CreateNewTask()
    {
        Console.WriteLine("\n=== Создание новой задачи ===");

        Console.Write("Название задачи: ");
        string title = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Описание: ");
        string description = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Исполнитель (ФИО или логин): ");
        string assignee = Console.ReadLine()?.Trim() ?? "Не назначен";

        // Ввод даты с проверкой
        DateTime dueDate;
        while (true)
        {
            Console.Write("Срок выполнения (yyyy-MM-dd HH:mm): ");
            string input = Console.ReadLine()?.Trim() ?? "";

            if (DateTime.TryParse(input, out dueDate))
            {
                if (dueDate < DateTime.Now)
                    Console.WriteLine("Внимание: дата в прошлом. Всё равно продолжаем.");
                break;
            }
            Console.WriteLine("Неверный формат даты! Попробуйте ещё раз.");
        }

        Console.Write("Приоритет (1 - низкий, 2 - средний, 3 - высокий): ");
        int priority = int.TryParse(Console.ReadLine(), out int p) ? Math.Clamp(p, 1, 3) : 1;
        // Создаём задачу
        var newTask = new TaskItem
        {
            Title = title,
            Description = description,
            Assignee = assignee,
            DueDate = dueDate,
            Priority = priority,
            Status = "ToDo"
        };

        // Автоматическое присвоение ID
        newTask.Id = TaskItem.GetNextId();

        return newTask;
    }

    // Изменение статуса задачи 
    public static void ChangeTaskStatus(List<TaskItem> tasks)
    {
        Console.Write("Введите ID задачи для изменения статуса: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                Console.WriteLine($"Текущий статус: {task.Status}");
                Console.Write("Новый статус (ToDo / InProgress / Done): ");
                task.Status = Console.ReadLine()?.Trim() ?? task.Status;
                Console.WriteLine("Статус обновлён!");
            }
            else
            {
                Console.WriteLine("Задача с таким ID не найдена.");
            }
        }
    }
}