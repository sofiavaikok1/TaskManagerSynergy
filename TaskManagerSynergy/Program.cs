
using System;

using TaskManagerSynergy.Models;
using TaskManagerSynergy.Modules;           

namespace TaskManagerSynergy;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "TaskManagerSynergy - Управление задачами в ИТ-проекте";

        var storage = new StorageModule();
        List<TaskItem> tasks = storage.LoadTasks();
        // Присваиваем ID новым задачам
        if (tasks.Any())
        {
            int maxId = tasks.Max(t => t.Id);
            TaskItem.SetNextId(maxId + 1);  
        }

        bool exit = false;
        
       // IntegrationSmokeTest();  раскомментировать для теста   

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("   TaskManagerSynergy - Управление задачами");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Добавить новую задачу");
            Console.WriteLine("2. Показать все задачи");
            Console.WriteLine("3. Показать ближайшие задачи (уведомления)");
            Console.WriteLine("4. Отчёт по проекту");
            Console.WriteLine("5. Изменить статус задачи");
            Console.WriteLine("6. Сохранить и выйти");
            Console.WriteLine("==========================================");
            Console.Write("Выберите действие (1-6): ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        var newTask = InputModule.CreateNewTask();
                        tasks.Add(newTask);
                        Console.WriteLine("\n Задача успешно добавлена!");
                        break;

                    case "2":
                        ReportModule.ShowAllTasks(tasks);
                        break;

                    case "3":
                        ReportModule.ShowUpcomingTasks(tasks, 72); // 72 часа = 3 дня
                        break;

                    case "4":
                        ReportModule.ShowProjectProgress(tasks);
                        break;

                    case "5":
                        InputModule.ChangeTaskStatus(tasks);
                        break;

                    case "6":
                        storage.SaveTasks(tasks);
                        Console.WriteLine("\n💾 Данные сохранены. До свидания!");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("❌ Неверный выбор. Попробуйте ещё раз.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            if (!exit)
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }
    // Простой интеграционный тест 
    static void IntegrationSmokeTest()
    {
        Console.WriteLine("\n=== Запуск простого теста интеграции ===");

        var storage = new StorageModule("test_tasks.json");
        var testTasks = new List<TaskItem>
        {
            new TaskItem
            {
                Title = "Тестовая задача",
                Description = "Для проверки модулей",
                Assignee = "Тестер",
                DueDate = DateTime.Now.AddDays(1),
                Priority = 2
            }
        };

        storage.SaveTasks(testTasks);
        var loaded = storage.LoadTasks();

        Console.WriteLine($"Сохранено и загружено задач: {loaded.Count}");
        ReportModule.ShowUpcomingTasks(loaded, 48);

        // Очистка
        if (File.Exists("test_tasks.json"))
            File.Delete("test_tasks.json");

        Console.WriteLine("Простой тест пройден успешно!");
    }
}