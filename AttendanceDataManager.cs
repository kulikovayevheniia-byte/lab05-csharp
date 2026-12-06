using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Attendance
{
    /// <summary>
    /// "Клас 2": містить журнал (колекцію записів відомості) і статичні методи додавання даних,
    /// запису у файл, читання з файлу та виведення на консоль.
    /// </summary>
    public static class AttendanceDataManager
    {
        public const char Delimiter = ';';
        private static AttendanceJournal journal;

        /// <summary>Створює порожній журнал для дисципліни.</summary>
        public static void Init(Course course) => journal = new AttendanceJournal(course);

        public static AttendanceJournal Journal =>
            journal ?? throw new InvalidOperationException("Журнал не створено");

        /// <summary>Додавання: реєструє пропуск, за потреби створюючи студента й записуючи його на дисципліну.</summary>
        public static AttendanceRecord Add(string studentName, DateOnly date, int lessonNumber, int hours)
        {
            Course course = Journal.Course;
            Student s = FindStudent(course, studentName);
            bool created = false;
            if (s == null)
            {
                s = new Student(studentName);
                course.Enroll(s);
                created = true;
            }
            try
            {
                return journal.RegisterAbsence(s, date, lessonNumber, hours);
            }
            catch
            {
                if (created) course.Unenroll(s);   // не лишаємо студента, якщо запис відхилено
                throw;
            }
        }

        /// <summary>Підтвердження причини для запису з номером (рядок таблиці, з 1).</summary>
        public static void ConfirmExcuse(int row, string reason, int hours) =>
            Journal.ConfirmExcuse(RecordAt(row).Id, reason, hours);

        public static void RemoveRecord(int row) => Journal.RemoveRecord(RecordAt(row).Id);

        private static AttendanceRecord RecordAt(int row)
        {
            var list = Journal.Records;
            if (row < 1 || row > list.Count)
                throw new ArgumentException($"Немає запису з номером {row} (є 1..{list.Count})");
            return list[row - 1];
        }

        private static Student FindStudent(Course course, string name)
        {
            string n = (name ?? "").Trim();
            foreach (var s in course.Students)
                if (string.Equals(s.FullName, n, StringComparison.CurrentCultureIgnoreCase)) return s;
            return null;
        }

        private static string Clean(string s) => (s ?? "").Replace(Delimiter, ',');

        /// <summary>Запис журналу у текстовий файл (UTF-8): один запис на рядок.</summary>
        public static void SaveData(string fileName)
        {
            AttendanceJournal j = Journal;
            using (var sw = new StreamWriter(fileName, false, new UTF8Encoding(false)))
            {
                foreach (var r in j.Records)
                {
                    sw.WriteLine(string.Join(Delimiter.ToString(),
                        Clean(j.Course.Code), Clean(j.Course.Title), Clean(r.Student.FullName),
                        r.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        r.LessonNumber, r.HoursMissed, r.ExcusedHours, Clean(r.ExcuseReason)));
                }
            }
        }

        /// <summary>
        /// Читання журналу з файлу. Поточний журнал замінюється. Некоректні рядки пропускаються
        /// з повідомленням; інваріанти перевіряються тими самими методами моделі.
        /// </summary>
        /// <returns>кількість завантажених записів</returns>
        public static int ReadData(string fileName)
        {
            Course course = null;
            AttendanceJournal loaded = null;
            int count = 0;
            using (var sr = new StreamReader(fileName, Encoding.UTF8))
            {
                string line;
                int n = 0;
                while ((line = sr.ReadLine()) != null)
                {
                    n++;
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    Student created = null;   // студент, доданий цим рядком
                    try
                    {
                        string[] f = line.Split(Delimiter);
                        if (f.Length != 8) throw new FormatException($"очікувалось 8 полів, отримано {f.Length}");
                        if (course == null)
                        {
                            course = new Course(f[0], f[1]);
                            loaded = new AttendanceJournal(course);
                        }
                        else if (course.Code != f[0].Trim())
                        {
                            throw new FormatException("інша дисципліна: " + f[0]);
                        }
                        Student s = FindStudent(course, f[2]);
                        if (s == null) { s = new Student(f[2]); course.Enroll(s); created = s; }
                        if (!DateOnly.TryParseExact(f[3].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                DateTimeStyles.None, out DateOnly date))
                            throw new FormatException("хибна дата: " + f[3]);
                        if (!int.TryParse(f[4].Trim(), out int lesson) || !int.TryParse(f[5].Trim(), out int hours)
                            || !int.TryParse(f[6].Trim(), out int excused))
                            throw new FormatException("хибне число у рядку");
                        AttendanceRecord r = loaded.RegisterAbsence(s, date, lesson, hours);
                        if (excused > 0)
                        {
                            try { loaded.ConfirmExcuse(r.Id, f[7], excused); }
                            catch { loaded.RemoveRecord(r.Id); throw; }
                        }
                        count++;
                    }
                    catch (Exception e) when (e is FormatException || e is ArgumentException
                                              || e is InvalidOperationException)
                    {
                        if (created != null && course.IsEnrolled(created)) course.Unenroll(created);
                        Console.WriteLine($"Рядок {n} пропущено: {e.Message}");
                    }
                }
            }
            if (loaded == null)
            {
                Console.WriteLine("Файл не містить коректних записів, журнал не змінено.");
                return 0;
            }
            journal = loaded;
            return count;
        }

        private static string Line(params int[] widths)
        {
            var sb = new StringBuilder("+");
            foreach (int w in widths) sb.Append('-', w + 2).Append('+');
            return sb.ToString();
        }

        private static string Cut(string s, int n)
        {
            if (s == null) return "";
            return s.Length <= n ? s : s.Substring(0, n - 1) + "…";
        }

        /// <summary>Виведення відомості таблицею з горизонтальними й вертикальними лініями.</summary>
        public static void PrintData()
        {
            AttendanceJournal j = Journal;
            Console.WriteLine("Дисципліна: " + j.Course);
            if (j.Records.Count == 0) { Console.WriteLine("Журнал порожній."); return; }
            string sep = Line(3, 22, 10, 4, 8, 8, 7, 24);
            const string row = "| {0,-3} | {1,-22} | {2,-10} | {3,-4} | {4,8} | {5,8} | {6,7} | {7,-24} |";
            Console.WriteLine(sep);
            Console.WriteLine(row, "№", "Студент", "Дата", "Пара", "Пропущ.", "Виправд.", "Невипр.", "Причина");
            Console.WriteLine(sep);
            int i = 1;
            foreach (var r in j.Records)
                Console.WriteLine(row, i++, Cut(r.Student.FullName, 22), r.Date.ToString("yyyy-MM-dd"),
                    r.LessonNumber, r.HoursMissed, r.ExcusedHours, r.UnexcusedHours, Cut(r.ExcuseReason, 24));
            Console.WriteLine(sep);
        }

        /// <summary>Підсумок по студентах: пропущені, виправдані, без поважної причини.</summary>
        public static void PrintSummary()
        {
            AttendanceJournal j = Journal;
            if (j.Course.Students.Count == 0) { Console.WriteLine("Немає студентів."); return; }
            string sep = Line(22, 8, 8, 7);
            const string row = "| {0,-22} | {1,8} | {2,8} | {3,7} |";
            Console.WriteLine("Дисципліна: " + j.Course);
            Console.WriteLine(sep);
            Console.WriteLine(row, "Студент", "Пропущ.", "Виправд.", "Невипр.");
            Console.WriteLine(sep);
            int all = 0, exc = 0;
            foreach (var s in j.Course.Students)
            {
                int t = j.TotalMissedHours(s), x = j.TotalExcusedHours(s);
                all += t; exc += x;
                Console.WriteLine(row, Cut(s.FullName, 22), t, x, j.UnexcusedHours(s));
            }
            Console.WriteLine(sep);
            Console.WriteLine(row, "РАЗОМ", all, exc, all - exc);
            Console.WriteLine(sep);
        }
    }
}
