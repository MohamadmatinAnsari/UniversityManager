using System.Collections.Generic;

namespace UniversityManager
{
    public class Student
    {
        public FirstName FirstName { get; }
        public LastName LastName { get; }
        public StudentCode StudentCode { get; }
        public List<StudentLessonChoice> LessonChoices { get; }

        public Student(string firstName, string lastName, StudentCode studentCode, List<StudentLessonChoice> lessonChoices)
        {
            FirstName = FirstName.Create(firstName);
            LastName = LastName.Create(lastName);
            StudentCode = studentCode;
            LessonChoices = lessonChoices ?? new List<StudentLessonChoice>();
        }
    }
}
