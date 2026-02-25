using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Student
{
    // Attributes
    public int StudentID { get; set; }
    public string Name { get; set; }
    public string Course { get; set; }
    public int Grade { get; set; }

    // Constructor
    public Student(int studentID, string name, string course, int grade)
    {
        StudentID = studentID;
        Name = name;
        Course = course;
        Grade = grade;
    }

    // Method to return student record as a string
    public override string ToString()
    {
        return $"{StudentID},{Name},{Course},{Grade}";
    }
}

class Program
{
    static void Main()
    {
        // Task 1 - Creating the student file
        List<Student> students = new List<Student>
        {
            new Student(101, "John", "BSIT", 89),
            new Student(102, "Maria", "BSCS", 92),
            new Student(103, "Paul", "BSIT", 75),
            new Student(104, "Ana", "BSCS", 85),
            new Student(105, "Mark", "BSIT", 90)
        };

        string filePath = "students.txt";

        // Write student records to file
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (Student student in students)
            {
                writer.WriteLine(student.ToString());
            }
        }

        // Task 2 - Read file and perform LINQ operations

        // Read all lines from the file and convert them into a list of Student objects
        List<Student> readStudents = File.ReadAllLines(filePath)
                                          .Select(line => line.Split(','))
                                          .Select(parts => new Student(
                                              int.Parse(parts[0]),
                                              parts[1],
                                              parts[2],
                                              int.Parse(parts[3])
                                          ))
                                          .ToList();

        // 1. Display students with Grade greater than 85
        var highGradeStudents = readStudents.Where(s => s.Grade > 85);
        Console.WriteLine("Students with Grade > 85");
        foreach (var student in highGradeStudents)
        {
            Console.WriteLine($"{student.Name} - {student.Grade}");
        }

        // 2. Display students sorted by Grade (Descending)
        var sortedStudents = readStudents.OrderByDescending(s => s.Grade);
        Console.WriteLine("\nSorted by Grade (Descending)");
        foreach (var student in sortedStudents)
        {
            Console.WriteLine($"{student.Name} - {student.Grade}");
        }

        // 3. Display only student Names using projection
        var studentNames = readStudents.Select(s => s.Name);
        Console.WriteLine("\nStudent Names:");
        foreach (var name in studentNames)
        {
            Console.WriteLine(name);
        }

        // 4. Display the Average grade
        var averageGrade = readStudents.Average(s => s.Grade);
        Console.WriteLine($"\nAverage Grade: {averageGrade:F2}");
    }
}