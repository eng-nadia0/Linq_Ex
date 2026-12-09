

//data for excercises
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Grade { get; set; }
    public string City { get; set; } = "";

    public override string ToString() => $"{Id}, {Name} ({Grade}, {City})";

}

public static class ExerciseData
{
    public static readonly List<Student> Students = new()
    {
         new Student { Id = 1,  Name = "Ahmed",   Grade = 85, City = "Minya" },
        new Student { Id = 2,  Name = "Sara",    Grade = 45, City = "Cairo" },
        new Student { Id = 3,  Name = "Omar",    Grade = 92, City = "Minya" },
        new Student { Id = 4,  Name = "Mona",    Grade = 60, City = "Cairo" },
        new Student { Id = 5,  Name = "Ali",     Grade = 70, City = "Giza" },
        new Student { Id = 6,  Name = "Nour",    Grade = 85, City = "Minya" },
        new Student { Id = 7,  Name = "Youssef", Grade = 55, City = "Alexandria" },
        new Student { Id = 8,  Name = "Hana",    Grade = 95, City = "Giza" },
        new Student { Id = 9,  Name = "Khaled",  Grade = 38, City = "Cairo" },
        new Student { Id = 10, Name = "Laila",   Grade = 78, City = "Alexandria" },
        new Student { Id = 11, Name = "Adam",    Grade = 60, City = "Minya" },
        new Student { Id = 12, Name = "Salma",   Grade = 88, City = "Cairo" },
        new Student { Id = 13, Name = "Ziad",    Grade = 49, City = "Giza" },
        new Student { Id = 14, Name = "Yara",    Grade = 73, City = "Minya" },
        new Student { Id = 15, Name = "Amr",     Grade = 67, City = "Alexandria" },
    };
}





//////////////////////////////////////
public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int StudentId { get; set; }   // FK -> Student.Id
}

public static class CourseData
{
    public static readonly List<Course> Courses = new()
    {
        new Course { Id = 1, Title = "Programming", StudentId = 1 },   // Ahmed
        new Course { Id = 2, Title = "Databases",   StudentId = 1 },   // Ahmed
        new Course { Id = 3, Title = "Networks",    StudentId = 2 },   // Sara
        new Course { Id = 4, Title = "Algorithms",  StudentId = 3 },   // Omar
        new Course { Id = 5, Title = "Programming", StudentId = 3 },   // Omar
        new Course { Id = 6, Title = "AI",          StudentId = 3 },   // Omar
        new Course { Id = 7, Title = "Databases",   StudentId = 6 },   // Nour
        new Course { Id = 8, Title = "Networks",    StudentId = 8 },   // Hana
    };
}

