using System;
using System.Collections.Generic;

namespace lab7
{
    class Program
    {
        static void Main(string[] args)
        {
            DbManager db = new DbManager();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n--- МЕНЮ ПЛАНИРОВЩИКА ---");
                Console.WriteLine("1. Инициализация базы данных");
                Console.WriteLine("2. Добавить задачу");
                Console.WriteLine("3. Удалить по ID");
                Console.WriteLine("4. Важные (Приоритет >= 4)");
                Console.WriteLine("5. Невыполненные");
                Console.WriteLine("6. Средний приоритет");
                Console.WriteLine("7. Завершено задач");
                Console.WriteLine("8. Просмотр базы");
                Console.WriteLine("9. Чтение и выбор базы данных");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыбор: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Инициализация базы данных");
                        db.InitializeDatabase();
                        break;

                    case "2":
                        Console.WriteLine("\nВвод новой задачи");

                        Console.Write("Введите ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Ошибка: ID должен быть числом! Операция прервана.");
                            break;
                        }

                        Console.Write("Введите заголовок: ");
                        string title = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(title))
                        {
                            Console.WriteLine("Ошибка: Заголовок не может быть пустым!");
                            break;
                        }

                        Console.Write("Введите время (ЧЧ:ММ): ");
                        string time = Console.ReadLine();

                        Console.Write("Введите приоритет (1-5): ");
                        if (!int.TryParse(Console.ReadLine(), out int prio))
                        {
                            Console.WriteLine("Ошибка: Приоритет должен быть числом! Операция прервана.");
                            break;
                        }

                        db.AddTask(new Schduler(id, prio, time, title, false));
                        break;

                    case "3":
                        Console.Write("Введите ID для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int removeId))
                            db.DeleteById(removeId);
                        break;

                    case "4":
                        Console.WriteLine("Важные (Приоритет >= 4)");
                        var high = db.GetHighPriorityTasks(4);
                        foreach (var t in high) Console.WriteLine(t.ToString());
                        break;

                    case "5":
                        Console.WriteLine("Невыполненные");
                        var unfinished = db.GetUnfinishedTasks();
                        foreach (var t in unfinished) Console.WriteLine(t.ToString());
                        break;

                    case "6":
                        Console.WriteLine("Средний проритет: " + db.GetAveragePriority());
                        break;

                    case "7":
                        Console.WriteLine("Завершено задач: " + db.GetCompletedCount());
                        break;

                    case "8":
                        Console.WriteLine("ID\tСтатус\tЗаголовок\tВремя\tПриоритет");
                        foreach (var t in db.Tasks) Console.WriteLine(t.ToString());
                        break;

                    case "9":
                        Console.WriteLine("Чтение базы данных");
                        db.SelectAndReadDatabase();
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Неверный пункт.");
                        break;

                }
            }
        }
    }
}