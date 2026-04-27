using System;
using System.Linq;

namespace lab7
{
    internal class DbManager
    {
        private string _fileName;
        private string _baseDirectory;
        public List<Schduler> Tasks = new List<Schduler>();

        public DbManager()
        {
            this._fileName = "";
            this._baseDirectory = "/home/openbag/Desktop/c#-labs/lab8/lab8/";

            Tasks = ReadFromFile();

            if (Tasks.Count == 0)
            {
                SeedData();
                SaveToFile();
            }
        }

        public void InitializeDatabase()
        {
            Console.Write("Введите название нового файла базы данных: ");
            string input = Console.ReadLine();
            _fileName = _baseDirectory + input;

            Tasks.Clear();

            SeedData();

            SaveToFile();

            Console.WriteLine("Файл успешно создан.");
        }

        public List<Schduler> ReadFromFile()
        {
            List<Schduler> tempTasks = new List<Schduler>();
            if (!File.Exists(_fileName))
            {
                return tempTasks;
            }

            try
            {
                using (BinaryReader reader = new BinaryReader(File.Open(_fileName, FileMode.Open)))
                {
                    while (reader.PeekChar() != -1)
                    {
                        Schduler task = new Schduler();
                        task.Id = reader.ReadInt32();
                        task.Priority = reader.ReadInt32();
                        task.Time = reader.ReadString();
                        task.Title = reader.ReadString();
                        task.IsCompleted = reader.ReadBoolean();
                        tempTasks.Add(task);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при чтении файла: " + ex.Message);
            }
            return tempTasks;
        }

        public void SelectAndReadDatabase()
        {
            Console.Write("Введите название файла базы данных для чтения: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Имя файла не может быть пустым.");
                return;
            }

            _fileName = _baseDirectory + input;

            if (File.Exists(_fileName))
            {
                Tasks = ReadFromFile();
                Console.WriteLine("Успешно загружено.");
            }
            else
            {
                Console.WriteLine("Ошибка: Файл с таким названием не найден.");
            }
        }
        public void SaveToFile()
        {
            try
            {
                using (BinaryWriter writer = new BinaryWriter(File.Open(_fileName, FileMode.Create)))
                {
                    foreach (var task in Tasks)
                    {
                        writer.Write(task.Id);
                        writer.Write(task.Priority);
                        writer.Write(task.Time);
                        writer.Write(task.Title);
                        writer.Write(task.IsCompleted);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при сохранении файла: " + ex.Message);
            }
        }

        public void DeleteById(int id)
        {
            var taskToRemove = Tasks.FirstOrDefault(t => t.Id == id);
            if (taskToRemove != null)
            {
                Tasks.Remove(taskToRemove);
                SaveToFile();
                Console.WriteLine("Задача с ID " + id + " удалена.");
            }
            else
            {
                Console.WriteLine("Задача с таким ID не найдена.");
            }
        }

        public void AddTask(Schduler newTask)
        {
            foreach (var t in Tasks)
            {
                if (t.Id == newTask.Id)
                {
                    Console.WriteLine("Ошибка: Задача с ID " + newTask.Id + " уже существует!");
                    return;
                }
            }

            if (newTask.Priority < 1 || newTask.Priority > 5)
            {
                Console.WriteLine("Ошибка: Приоритет должен быть от 1 до 5!");
                return;
            }

            bool isTimeValid = true;
            if (newTask.Time.Length != 5 || newTask.Time[2] != ':')
            {
                isTimeValid = false;
            }
            else
            {
                string hh = newTask.Time.Substring(0, 2);
                string mm = newTask.Time.Substring(3, 2);
                if (!int.TryParse(hh, out int h) || !int.TryParse(mm, out int m)) isTimeValid = false;
                else if (h < 0 || h > 23 || m < 0 || m > 59) isTimeValid = false;
            }

            if (!isTimeValid)
            {
                Console.WriteLine("Ошибка: Неверный формат времени (нужно 00:00)!");
                return;
            }

            Tasks.Add(newTask);
            SaveToFile();
            Console.WriteLine("Задача успешно добавлена и сохранена!");
        }

        public List<Schduler> GetHighPriorityTasks(int minPriority)
        {
            return Tasks.Where(t => t.Priority >= minPriority).ToList();
        }

        public List<Schduler> GetUnfinishedTasks()
        {
            return Tasks.Where(t => t.IsCompleted == false).ToList();
        }

        public double GetAveragePriority()
        {
            if (Tasks.Any())
            {
                return Tasks.Average(t => t.Priority);
            }
            else
            {
                return 0;
            }
        }

        public int GetCompletedCount()
        {
            return Tasks.Count(t => t.IsCompleted == true);
        }

        private void SeedData()
        {
            Tasks.Add(new Schduler(1, 5, "08:00", "Подъем", true));
            Tasks.Add(new Schduler(2, 4, "10:00", "Лаба по C#", false));
            Tasks.Add(new Schduler(3, 5, "14:00", "Пивко", false));
            Tasks.Add(new Schduler(4, 5, "18:00", "Пресс качат, мышцы качат", false));
            Tasks.Add(new Schduler(5, 1, "20:00", "Матан решать", false));
        }
    }
}