using System;
using System.Collections.Generic;

interface IPrintable
{
    void PrintInfo();
}

interface ICountable
{
    int CountItems();
}


public class Student : IPrintable
{
    public string FullName { get; set; }
    public string GroupName { get; set; }

    public Student(string fullName, string groupName)
    {
        FullName = fullName;
        GroupName = groupName;
    }

    public override string ToString()
    {
        return FullName + " Группа:" + GroupName;
    }

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
    }
}

public class Group : IPrintable, ICountable
{
    public string Name;
    public List<Student> Students = new List<Student>();

    public Group(string name) { Name = name; }

    public override string ToString() => $"Группа {Name}, студентов: {Students.Count}";

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
        foreach (var student in Students)
            student.PrintInfo();
    }

    public int CountItems()
    {
        return Students.Count;
    }
}

public class Course : IPrintable, ICountable
{
    public int Number;
    public List<Group> Groups = new List<Group>();

    public Course(int number) { Number = number; }

    public override string ToString() => $"Курс {Number}, групп: {Groups.Count}";

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
        foreach (var group in Groups)
            group.PrintInfo();
    }

    public int CountItems()
    {
        int totalStudents = 0;
        foreach (var group in Groups)
            totalStudents += group.CountItems();
        return totalStudents;
    }
}
public class Institute : IPrintable, ICountable
{
    public string Name;
    public List<string> Subjects = new List<string>();
    public List<Course> Courses = new List<Course>();

    public Institute(string name) { Name = name; }

    public override string ToString() => $"Институт: {Name}, курсов: {Courses.Count}, предметов: {Subjects.Count}";

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
        Console.WriteLine("Предметы:");
        foreach (var subject in Subjects)
            Console.WriteLine(" - " + subject);
        foreach (var course in Courses)
            course.PrintInfo();
    }

    public int CountItems()
    {
        int totalStudents = 0;
        foreach (var course in Courses)
            totalStudents += course.CountItems();
        return totalStudents;
    }
}

public class Subject : IPrintable
{
    public string Name { get; set; }
    public string Department { get; set; }

    public Subject(string name, string department)
    {
        Name = name;
        Department = department;
    }

    public override string ToString()
    {
        return Name + " Кафедра:" + Department;
    }

    public void PrintInfo()
    {
        Console.WriteLine(ToString());
    }
}

// Делегат для многоадресного вызова методов
delegate void MultiDelegate();

class Program
{
    static void Main()
    {
        var student1 = new Student("Иван Иванов", "А-01");
        var student2 = new Student("Мария Петрова", "A-01");
        var group = new Group("А-01");
        group.Students.Add(student1);
        group.Students.Add(student2);

        var course = new Course(1);
        course.Groups.Add(group);

        var institute = new Institute("ИТИС");
        institute.Courses.Add(course);
        institute.Subjects.Add("Математика");
        institute.Subjects.Add("Программирование");

        var subject = new Subject("Физика", "Физический факультет");

        // Многоадресный делегат
        MultiDelegate multiDelegate = group.PrintInfo;
        multiDelegate += course.PrintInfo;
        multiDelegate += institute.PrintInfo;
        multiDelegate += subject.PrintInfo;

        // Вызов всех методов через делегат
        multiDelegate();

        // Использование метода CountItems через интерфейс
        Console.WriteLine("Количество студентов в группе: " + group.CountItems());
        Console.WriteLine("Общее количество студентов на курсе: " + course.CountItems());
        Console.WriteLine("Общее количество студентов в институте: " + institute.CountItems());
    }
}


