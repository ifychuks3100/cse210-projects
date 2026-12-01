using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Shapes Project.");

        Square square = new Square("Red", 5.0);
        Console.WriteLine($"Square has a color of {square.GetColor()}, and an area of {square.GetArea()}");

        Rectangle rectangle = new Rectangle("Blue", 4.0, 6.0);
        Console.WriteLine($"Rectangle has a color of {rectangle.GetColor()}, and an area of {rectangle.GetArea()}");

        Circle circle = new Circle("Green", 3.0);
        Console.WriteLine($"Circle has a color of {circle.GetColor()}, and an area of {circle.GetArea()}");

        List<Shape> shapes = new List<Shape>();
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"Shape has a color of {shape.GetColor()}, and an area of {shape.GetArea()}");
        }
    }
}