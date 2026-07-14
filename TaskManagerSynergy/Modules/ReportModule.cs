using TaskManagerSynergy.Models;
namespace TaskManagerSynergy.Modules;
// Модуль уведомлений и отчётности
public static class ReportModule
{
    // Показать ближайшие задачи (уведомления)
    public static void ShowUpcomingTasks(List<TaskItem> tasks, int hoursAhead = 48)
    {
        var now = DateTime.Now;
        var upcoming = tasks
            .Where(t => t.Status != "Done" && t.DueDate >= now && t.DueDate <= now.AddHours(hoursAhead))
            .OrderBy(t => t.DueDate)
            .ToList();

        Console.WriteLine($"\n=== Ближайшие задачи (на ближайшие {hoursAhead} часов) ===");

        if (!upcoming.Any())
        {
            Console.WriteLine("В ближайшее время просрочек и срочных задач нет ");
            return;
        }

        foreach (var task in upcoming)
        {
            Console.WriteLine(task);
        }
    }

    // Отчёт по состоянию проекта
    public static void ShowProjectProgress(List<TaskItem> tasks)
    {
        if (!tasks.Any())
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        int total = tasks.Count;
        int done = tasks.Count(t => t.Status == "Done");
        int inProgress = tasks.Count(t => t.Status == "InProgress");
        int todo = total - done - inProgress;

        double progress = (double)done / total * 100;

        Console.WriteLine("\n=== Отчёт по проекту ===");
        Console.WriteLine($"Всего задач: {total}");
        Console.WriteLine($"Выполнено: {done} ({progress:F1}%)");
        Console.WriteLine($"В работе: {inProgress}");
        Console.WriteLine($"К выполнению: {todo}");

        // Просроченные задачи
        var overdue = tasks.Where(t => t.Status != "Done" && t.DueDate < DateTime.Now).ToList();
        if (overdue.Any())
        {
            Console.WriteLine($"\n Просроченные задачи ({overdue.Count}):");
            foreach (var t in overdue)
                Console.WriteLine($"   - {t}");
        }
    }

    // Показать все задачи
    // Показать все задачи с ID
    public static void ShowAllTasks(List<TaskItem> tasks)
    {
        Console.WriteLine("\n=== Все задачи ===");
        if (!tasks.Any())
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        foreach (var task in tasks.OrderBy(t => t.DueDate))
        {
            Console.WriteLine($"ID: {task.Id} | {task}");
        }

        Console.WriteLine("\nДля изменения статуса используй ID задачи.");
    }
}