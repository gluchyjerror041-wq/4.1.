using System;

public interface IFigure
{
    double CalculateArea();
    double CalculatePerimeter();
}

public class Circle : IFigure
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double CalculateArea() => Math.PI * Radius * Radius;

    public double CalculatePerimeter() => 2 * Math.PI * Radius;
}

public class Rectangle : IFigure
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public double CalculateArea() => Width * Height;

    public double CalculatePerimeter() => 2 * (Width + Height);
}

public class Triangle : IFigure
{
    public double SideA { get; set; }
    public double SideB { get; set; }
    public double SideC { get; set; }

    public Triangle(double sideA, double sideB, double sideC)
    {
        SideA = sideA;
        SideB = sideB;
        SideC = sideC;
    }

    public double CalculateArea()
    {
        double s = (SideA + SideB + SideC) / 2;
        return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
    }

    public double CalculatePerimeter() => SideA + SideB + SideC;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите фигуру (1 - Круг, 2 - Прямоугольник, 3 - Треугольник):");
        int choice = int.Parse(Console.ReadLine());

        IFigure figure = null;

        switch (choice)
        {
            case 1:
                Console.WriteLine("Введите радиус круга:");
                double radius = double.Parse(Console.ReadLine());
                figure = new Circle(radius);
                break;
            case 2:
                Console.WriteLine("Введите ширину и высоту прямоугольника:");
                double width = double.Parse(Console.ReadLine());
                double height = double.Parse(Console.ReadLine());
                figure = new Rectangle(width, height);
                break;
            case 3:
                Console.WriteLine("Введите длины сторон треугольника:");
                double sideA = double.Parse(Console.ReadLine());
                double sideB = double.Parse(Console.ReadLine());
                double sideC = double.Parse(Console.ReadLine());
                figure = new Triangle(sideA, sideB, sideC);
                break;
            default:
                Console.WriteLine("Неверный выбор.");
                return;
        }

        Console.WriteLine($"Площадь: {figure.CalculateArea()}");
        Console.WriteLine($"Периметр: {figure.CalculatePerimeter()}");
    }
}