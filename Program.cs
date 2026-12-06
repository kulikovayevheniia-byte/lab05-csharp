using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Attendance
{
    /// <summary>"Клас 3": головний метод - текстове меню роботи з журналом відвідування.</summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Початкові дані: дисципліна ===");
            while (true)
            {
                try
                {
                    AttendanceDataManager.Init(new Course(Ask("Код дисципліни: "), Ask("Назва дисципліни: ")));
                    break;
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine("Помилка даних: " + e.Message);
                }
            }

            bool run = true;
            while (run)
            {
                Console.WriteLine();
                Console.WriteLine("=== Журнал відвідування занять ===");
                Console.WriteLine("1. Зареєструвати пропуск (ввести запис з консолі)");
                Console.WriteLine("2. Підтвердити поважну причину пропуску");
                Console.WriteLine("3. Показати відомість (таблиця)");
                Console.WriteLine("4. Показати підсумок пропущених годин");
                Console.WriteLine("5. Зберегти відомість у файл");
                Console.WriteLine("6. Завантажити відомість з файлу");
                Console.WriteLine("7. Видалити запис");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();
                if (choice == null) break;
                try
                {
                    switch (choice.Trim())
                    {
                        case "1": AddRecord(); break;
                        case "2":
                            AttendanceDataManager.PrintData();
                            AttendanceDataManager.ConfirmExcuse(AskInt("Номер запису: "),
                                Ask("Причина: "), AskInt("Виправдано годин: "));
                            Console.WriteLine("Поважну причину підтверджено.");
                            break;
                        case "3": AttendanceDataManager.PrintData(); break;
                        case "4": AttendanceDataManager.PrintSummary(); break;
                        case "5":
                            AttendanceDataManager.SaveData(Ask("Ім'я файлу для запису: "));
                            Console.WriteLine("Збережено записів: " + AttendanceDataManager.Journal.Records.Count);
                            break;
                        case "6":
                            Console.WriteLine("Завантажено записів: " +
                                AttendanceDataManager.ReadData(Ask("Ім'я файлу для читання: ")));
                            break;
                        case "7":
                            AttendanceDataManager.PrintData();
                            AttendanceDataManager.RemoveRecord(AskInt("Номер запису: "));
                            Console.WriteLine("Запис видалено.");
                            break;
                        case "0": run = false; break;
                        default: Console.WriteLine("Невідомий пункт меню."); break;
                    }
                }
                catch (IOException e)
                {
                    Console.WriteLine("Помилка введення-виведення: " + e.Message);
                }
                catch (UnauthorizedAccessException e)
                {
                    Console.WriteLine("Помилка доступу до файлу: " + e.Message);
                }
                catch (Exception e) when (e is ArgumentException || e is InvalidOperationException
                                          || e is KeyNotFoundException || e is FormatException)
                {
                    Console.WriteLine("Помилка даних: " + e.Message);
                }
            }
            Console.WriteLine("Роботу завершено.");
        }

        private static string Ask(string prompt)
        {
            Console.Write(prompt);
            return (Console.ReadLine() ?? "").Trim();
        }

        private static int AskInt(string prompt)
        {
            string s = Ask(prompt);
            if (!int.TryParse(s, out int v)) throw new FormatException($"'{s}' - не ціле число");
            return v;
        }

        private static void AddRecord()
        {
            string name = Ask("ПІБ студента: ");
            string ds = Ask("Дата (РРРР-ММ-ДД): ");
            if (!DateOnly.TryParseExact(ds, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
                throw new FormatException($"'{ds}' - хибна дата, потрібен формат РРРР-ММ-ДД");
            int lesson = AskInt("Номер пари (1-6): ");
            int hours = AskInt("Пропущено годин (1-4): ");
            AttendanceDataManager.Add(name, date, lesson, hours);
            Console.WriteLine("Пропуск зареєстровано.");
        }
    }
}
