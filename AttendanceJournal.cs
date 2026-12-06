using System;
using System.Collections.Generic;

namespace Attendance
{
    /// <summary>Журнал дисципліни: володіє записами (композиція), охороняє інваріанти I2-I6.</summary>
    public class AttendanceJournal
    {
        private readonly List<AttendanceRecord> records = new List<AttendanceRecord>();

        public Course Course { get; }
        public IReadOnlyList<AttendanceRecord> Records => records.AsReadOnly();

        public AttendanceJournal(Course course)
        {
            Course = course ?? throw new ArgumentException("Дисципліна обов'язкова");
        }

        /// <summary>Реєстрація пропуску.</summary>
        public AttendanceRecord RegisterAbsence(Student student, DateOnly date, int lessonNumber, int hoursMissed)
        {
            if (!Course.IsEnrolled(student))                                  // I6
                throw new ArgumentException($"Студент {student} не записаний на {Course.Code}");
            foreach (var r in records)
                if (r.IsSameSession(student, date, lessonNumber))             // I3
                    throw new InvalidOperationException(
                        $"Пропуск {student} на {date:yyyy-MM-dd} (пара {lessonNumber}) уже зареєстровано");
            var record = new AttendanceRecord(student, Course, date, lessonNumber, hoursMissed); // I2, I4
            records.Add(record);
            return record;
        }

        /// <summary>Підтвердження поважної причини для запису з вказаним id.</summary>
        public void ConfirmExcuse(Guid recordId, string reason, int hours) => Find(recordId).Excuse(reason, hours);

        public void RemoveRecord(Guid recordId) => records.Remove(Find(recordId));

        public int TotalMissedHours(Student s) => SumHours(s, r => r.HoursMissed);
        public int TotalExcusedHours(Student s) => SumHours(s, r => r.ExcusedHours);
        public int UnexcusedHours(Student s) => TotalMissedHours(s) - TotalExcusedHours(s);

        private int SumHours(Student s, Func<AttendanceRecord, int> projection)
        {
            int sum = 0;
            foreach (var r in records) if (ReferenceEquals(r.Student, s)) sum += projection(r);
            return sum;
        }

        private AttendanceRecord Find(Guid id)
        {
            foreach (var r in records) if (r.Id == id) return r;
            throw new KeyNotFoundException($"Запис {id} не знайдено");
        }
    }
}
