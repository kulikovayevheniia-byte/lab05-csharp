using System;
using System.Collections.Generic;

namespace Attendance
{
    /// <summary>Дисципліна: єдина точка запису й відрахування студентів (інваріант I1).</summary>
    public class Course
    {
        private readonly List<Student> students = new List<Student>();

        public string Code { get; }
        public string Title { get; }
        public IReadOnlyList<Student> Students => students.AsReadOnly();

        public Course(string code, string title)
        {
            Code = Validation.RequireText(code, "Код дисципліни");
            Title = Validation.RequireText(title, "Назва дисципліни");
        }

        public bool IsEnrolled(Student s) => students.Contains(s);

        public void Enroll(Student student)
        {
            if (students.Contains(student))
                throw new InvalidOperationException($"Студент {student} уже записаний на {Code}");
            students.Add(student);
            student.LinkCourse(this);   // internal: лише Course керує зв'язком
        }

        public void Unenroll(Student student)
        {
            if (!students.Contains(student))
                throw new InvalidOperationException($"Студент {student} не записаний на {Code}");
            students.Remove(student);
            student.UnlinkCourse(this);
        }

        public override string ToString() => $"{Code} {Title}";
    }
}
