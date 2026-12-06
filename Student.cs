using System;
using System.Collections.Generic;

namespace Attendance
{
    /// <summary>Студент: ідентичність (Id), ім'я, перелік курсів лише для читання (інваріант I1).</summary>
    public class Student
    {
        private readonly List<Course> courses = new List<Course>();

        public Guid Id { get; } = Guid.NewGuid();
        public string FullName { get; }
        public IReadOnlyList<Course> Courses => courses.AsReadOnly();

        public Student(string fullName)
        {
            FullName = Validation.RequireText(fullName, "Ім'я студента");
        }

        // internal: зв'язок змінює лише Course
        internal void LinkCourse(Course c) => courses.Add(c);
        internal void UnlinkCourse(Course c) => courses.Remove(c);

        public override string ToString() => FullName;
    }
}
