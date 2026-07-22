using System;

class Student
{
    private int studentId;
    private string studentName;
    private string course;
    private int age;

    public Student(int id, string name, string courseName, int studentAge)
    {
        studentId = id;
        studentName = name;
        course = courseName;
        age = studentAge;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("\n--- Student Admission Details ---");
        Console.WriteLine("Student ID   : " + studentId);
        Console.WriteLine("Student Name : " + studentName);
        Console.WriteLine("Course       : " + course);
        Console.WriteLine("Age          : " + age);
    }
}

class Program
{
    static void Main()
    {
        Student student1 = new Student(23, "Santoshi Kumari", "CSE", 19);
        student1.DisplayDetails();
        Console.ReadLine();
    }
}