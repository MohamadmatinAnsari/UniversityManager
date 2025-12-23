namespace UniversityManager
{
    public class Teacher
    {
        public FirstName FirstName { get; }
        public LastName LastName { get; }
        public TeacherCode TeacherCode { get; }

        public Teacher(string firstName, string lastName, TeacherCode teacherCode)
        {
            FirstName = FirstName.Create(firstName);
            LastName = LastName.Create(lastName);
            TeacherCode = teacherCode;
        }

        public override string ToString() => $"{FirstName} {LastName} ({TeacherCode.Value})";
    }
}
