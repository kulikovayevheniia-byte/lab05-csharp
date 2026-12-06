using System;

namespace Attendance
{
    /// <summary>
    /// "Клас 1": один запис відомості - пропуск заняття.
    /// Створюється лише журналом (конструктор internal) - композиція (I2).
    /// </summary>
    public class AttendanceRecord
    {
        public const int MinHours = 1, MaxHours = 4;
        public const int MinLesson = 1, MaxLesson = 6;

        public Guid Id { get; } = Guid.NewGuid();
        public Student Student { get; }
        public Course Course { get; }
        public DateOnly Date { get; }
        public int LessonNumber { get; }
        public int HoursMissed { get; }
        public int ExcusedHours { get; private set; }
        public string ExcuseReason { get; private set; }
        public int UnexcusedHours => HoursMissed - ExcusedHours;

        internal AttendanceRecord(Student student, Course course, DateOnly date, int lessonNumber, int hoursMissed)
        {
            if (student == null || course == null)
                throw new ArgumentException("Студент і дисципліна обов'язкові");
            if (lessonNumber < MinLesson || lessonNumber > MaxLesson)   // I4
                throw new ArgumentOutOfRangeException(nameof(lessonNumber),
                    $"Номер пари має бути від {MinLesson} до {MaxLesson}");
            if (hoursMissed < MinHours || hoursMissed > MaxHours)       // I4
                throw new ArgumentOutOfRangeException(nameof(hoursMissed),
                    $"Кількість пропущених годин має бути від {MinHours} до {MaxHours}");
            Student = student;
            Course = course;
            Date = date;
            LessonNumber = lessonNumber;
            HoursMissed = hoursMissed;
        }

        /// <summary>Підтвердження поважної причини. Інваріант I5: 1 &lt;= hours &lt;= HoursMissed, причина обов'язкова.</summary>
        public void Excuse(string reason, int hours)
        {
            string trimmedReason = Validation.RequireText(reason, "Причина");
            if (hours < 1 || hours > HoursMissed)
                throw new ArgumentOutOfRangeException(nameof(hours),
                    $"Виправдати можна від 1 до {HoursMissed} год., передано {hours}");
            ExcusedHours = hours;
            ExcuseReason = trimmedReason;
        }

        internal bool IsSameSession(Student s, DateOnly d, int lesson) =>
            ReferenceEquals(Student, s) && Date == d && LessonNumber == lesson;   // I3
    }
}
