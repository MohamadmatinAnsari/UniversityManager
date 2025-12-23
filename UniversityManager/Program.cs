

//MOHAMMAD MATIN ANSARI



using System;
using System.Collections.Generic;

namespace UniversityManager
{
    class Program
    {
        static void Main(string[] args)
        {
            Teacher teacher1 = new Teacher("Ali", "Ahmadi", TeacherCode.Create("12345670"));
            Teacher teacher2 = new Teacher("Sara", "Moradi", TeacherCode.Create("12345671"));
            Teacher teacher3 = new Teacher("Reza", "Karimi", TeacherCode.Create("12345672"));
            Teacher teacher4 = new Teacher("Neda", "Hosseini", TeacherCode.Create("12345673"));

            Leason math = new Leason(LeasonCode.Create("12340"), "Math", 15, "101", new List<Teacher> { teacher1, teacher2 });
            Leason physics = new Leason(LeasonCode.Create("12341"), "Physics", 20, "102", new List<Teacher> { teacher2, teacher3 });
            Leason chemistry = new Leason(LeasonCode.Create("12342"), "Chemistry", 18, "103", new List<Teacher> { teacher3, teacher4 });
            Leason programming = new Leason(LeasonCode.Create("12343"), "Programming", 25, "104", new List<Teacher> { teacher1, teacher4 });

            Student s1 = new Student("Amir", "Nazari", StudentCode.Create("12345678910120"),
                new List<StudentLessonChoice> {
                    new StudentLessonChoice(math, teacher1, 17.5),
                    new StudentLessonChoice(programming, teacher4, 15.0)
                });

            Student s2 = new Student("Zahra", "Mohammadi", StudentCode.Create("12345678910121"),
                new List<StudentLessonChoice> {
                    new StudentLessonChoice(physics, teacher2, 18.0)
                });

            Student s3 = new Student("Pouya", "Ghasemi", StudentCode.Create("12345678910122"),
                new List<StudentLessonChoice> {
                    new StudentLessonChoice(chemistry, teacher3, 14.5),
                    new StudentLessonChoice(math, teacher2, 16.0)
                });

            Student s4 = new Student("Leila", "Rostami", StudentCode.Create("12345678910123"),
                new List<StudentLessonChoice> {
                    new StudentLessonChoice(programming, teacher1, 19.0)
                });

            var students = new List<Student> { s1, s2, s3, s4 };
            var teachers = new List<Teacher> { teacher1, teacher2, teacher3, teacher4 };
            var lessons = new List<Leason> { math, physics, chemistry, programming };

            Console.WriteLine("Enter input type: (teacher/student/lesson)");
            string role = Console.ReadLine()?.ToLower() ?? "";

            Console.WriteLine("Enter the corresponding code:");
            string code = Console.ReadLine() ?? "";

            if (role == "teacher")
            {
                var teacher = teachers.Find(t => t.TeacherCode.Value == code);
                if (teacher != null)
                {
                    Console.WriteLine("\n====================================");
                    Console.WriteLine(" TEACHER INFORMATION ");
                    Console.WriteLine("====================================");
                    Console.WriteLine($"{teacher.FirstName} {teacher.LastName} ({teacher.TeacherCode.Value})");

                    Console.WriteLine("\n--- Lessons taught ---");
                    foreach (var lesson in lessons)
                    {
                        if (lesson.Teachers.Contains(teacher))
                        {
                            Console.WriteLine($"Lesson: {lesson.Name}, Hours: {lesson.Hours}, Class: {lesson.ClassName}");
                        }
                    }

                    Console.WriteLine("\n--- Students who selected this teacher ---");
                    foreach (var student in students)
                    {
                        foreach (var choice in student.LessonChoices)
                        {
                            if (choice.Teacher == teacher)
                            {
                                Console.WriteLine($"- {student.FirstName} {student.LastName}, Lesson: {choice.Lesson.Name}, Grade: {choice.Grade}");
                            }
                        }
                    }
                    Console.WriteLine("====================================\n");
                }
                else Console.WriteLine("No teacher found with this code.");
            }
            else if (role == "student")
            {
                var student = students.Find(s => s.StudentCode.Value == code);
                if (student != null)
                {
                    Console.WriteLine("\n====================================");
                    Console.WriteLine(" STUDENT INFORMATION ");
                    Console.WriteLine("====================================");
                    Console.WriteLine($"{student.StudentCode.Value} - {student.FirstName} {student.LastName}");

                    Console.WriteLine("\n--- Lessons chosen ---");
                    double total = 0;
                    int count = 0;
                    foreach (var choice in student.LessonChoices)
                    {
                        Console.WriteLine($"Lesson: {choice.Lesson.Name}, Teacher: {choice.Teacher.FirstName} {choice.Teacher.LastName}, Grade: {choice.Grade}");
                        total += choice.Grade;
                        count++;
                    }
                    double avg = count > 0 ? total / count : 0;
                    Console.WriteLine($"\nAverage grade: {avg}");
                    Console.WriteLine("====================================\n");
                }
                else Console.WriteLine("No student found with this code.");
            }
            else if (role == "lesson")
            {
                var lesson = lessons.Find(l => l.LeasonCode.Value == code);
                if (lesson != null)
                {
                    Console.WriteLine("\n====================================");
                    Console.WriteLine(" LESSON INFORMATION ");
                    Console.WriteLine("====================================");
                    Console.WriteLine($"Class: {lesson.ClassName}, Lesson: {lesson.Name}");

                    Console.WriteLine("\n--- Teachers ---");
                    foreach (var teacher in lesson.Teachers)
                    {
                        Console.WriteLine($"- {teacher.FirstName} {teacher.LastName}");
                    }

                    Console.WriteLine("\n--- Students ---");
                    double total = 0;
                    int count = 0;
                    foreach (var student in students)
                    {
                        foreach (var choice in student.LessonChoices)
                        {
                            if (choice.Lesson == lesson)
                            {
                                Console.WriteLine($"- {student.FirstName} {student.LastName}, Grade: {choice.Grade}");
                                total += choice.Grade;
                                count++;
                            }
                        }
                    }
                    double avg = count > 0 ? total / count : 0;
                    Console.WriteLine($"\nClass Average: {avg}");
                    Console.WriteLine("====================================\n");
                }
                else Console.WriteLine("No lesson found with this code.");
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }

            foreach (var lesson in lessons)
            {
                PrintLessonAverage(lesson, students);
            }
        }

        static void PrintLessonAverage(Leason lesson, List<Student> students)
        {
            double total = 0;
            int count = 0;

            foreach (var student in students)
            {
                foreach (var choice in student.LessonChoices)
                {
                    if (choice.Lesson == lesson)
                    {
                        total += choice.Grade;
                        count++;
                    }
                }
            }

            double avg = count > 0 ? total / count : 0;
            Console.WriteLine($"Average for {lesson.Name}: {avg}");
        }
    }
}
