using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Homework Project.");

        // Assignment assignment1 = new Assignment("john", "Division");
        // MathAssignment math = new MathAssignment("John", "Mathematics", "Section 3.2", "Problems 1-5");
        WritingAssignment writeassignment = new WritingAssignment("Mary Waters", "European History", "The Causes of World War II by Mary Waters");
 
        // Console.WriteLine(assignment1.GetSummary());
        // Console.WriteLine(math.GetSummary());
        // Console.WriteLine(math.GetHomeworkList());
        Console.WriteLine(writeassignment.GetWritingInformation());

    }
}