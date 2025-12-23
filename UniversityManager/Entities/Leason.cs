using System;
using System.Collections.Generic;

namespace UniversityManager
{
    public class Leason
    {
        public string Name { get; }
        public int Hours { get; }
        public string ClassName { get; }
        public LeasonCode LeasonCode { get; }
        public List<Teacher> Teachers { get; }

        public Leason(LeasonCode leasonCode, string name, int hours, string className, List<Teacher> teachers)
        {
            LeasonCode = leasonCode;
            Name = name;
            Hours = hours;
            ClassName = className;
            Teachers = teachers ?? new List<Teacher>();
        }
    }

    public class StudentLessonChoice
    {
        public Leason Lesson { get; }
        public Teacher Teacher { get; }
        public double Grade { get; }

        public StudentLessonChoice(Leason lesson, Teacher teacher, double grade)
        {
            if (!lesson.Teachers.Contains(teacher))
                throw new ArgumentException("Selected teacher does not teach this lesson.");

            Lesson = lesson;
            Teacher = teacher;
            Grade = grade;
        }
    }
}
