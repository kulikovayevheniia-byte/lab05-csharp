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
    }
}
