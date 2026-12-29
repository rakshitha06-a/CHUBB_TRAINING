using System;

abstract class Shape
{
    public abstract double CalculateArea();

    public abstract double CalculatePerimeter();
}

// Rectangle class
class Rectangle : Shape
{
    public double Length { get; set; }
    public double Width { get; set; }

    public Rectangle(double length, double width)
    {
        Length = length;
        Width = width;
    }

    public override double CalculateArea()
    {
        return Length * Width;
    }

    public override double CalculatePerimeter()
    {
        return 2 * (Length + Width);
    }
}

// Circle class
class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }
}

// Square class
class Square : Shape
{
    public double Side { get; set; }

    public Square(double side)
    {
        Side = side;
    }

    public override double CalculateArea()
    {
        return Side * Side;
    }

    public override double CalculatePerimeter()
    {
        return 4 * Side;
    }
}

class Program
{
    static void Main()
    {
        Shape[] shapes =
        {
            new Rectangle(10, 5),
            new Circle(7),
            new Square(4)
        };

        foreach (Shape s in shapes)
        {
            Console.WriteLine("Area: " + s.CalculateArea().ToString("F2"));
            Console.WriteLine("Perimeter: " + s.CalculatePerimeter().ToString("F2"));
            Console.WriteLine();
        }

        // Shape s1 = new Shape(); 
        // Compilation error because Shape is abstract.
    }
}