//using System;
//using System.Collections.Generic;

//public abstract class Shape
//{
//    public string Color { get; set; }

//    public Shape(string color)
//    {
//        Color = color;
//    }

//    public abstract double Area();
//    public abstract double Perimeter();

//    public virtual string Describe() =>
//        $"A {Color} shape, area {Area()}, perimeter {Perimeter()}";
//}

//public class Circle : Shape
//{
//    public double Radius { get; set; }

//    public Circle(string color, double radius) : base(color)
//    {
//        Radius = radius;
//    }

//    public override double Area() =>
//        Math.PI * Radius * Radius;

//    public override double Perimeter() =>
//        2 * Math.PI * Radius;

//    public override string Describe() =>
//        $"A {Color} circle, area {Area()}, perimeter {Perimeter()}";

//    public override string ToString()
//    {
//        return $"Circle = Color: {Color}, Radius: {Radius}, Area: {Area()}, Perimeter: {Perimeter()}";
//    }
//}

//public class Rectangle : Shape
//{
//    public double Width { get; set; }
//    public double Height { get; set; }

//    public Rectangle(string color, double width, double height) : base(color)
//    {
//        Width = width;
//        Height = height;
//    }

//    public override double Area() =>
//        Width * Height;

//    public override double Perimeter() =>
//        2 * (Width + Height);

//    public override string Describe() =>
//        $"A {Color} rectangle, area {Area()}, perimeter {Perimeter()}";
//}

//public class Triangle : Shape
//{
//    public double SideA { get; set; }
//    public double SideB { get; set; }
//    public double SideC { get; set; }

//    public Triangle(string color, double a, double b, double c) : base(color)
//    {
//        SideA = a;
//        SideB = b;
//        SideC = c;
//    }

//    public override double Area()
//    {
//        double s = (SideA + SideB + SideC) / 2;
//        return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
//    }

//    public override double Perimeter() =>
//        SideA + SideB + SideC;

//    public override string Describe() =>
//        $"A {Color} triangle, area {Area()}, perimeter {Perimeter()}";
//}

//class Program
//{
//    static void Main()
//    {
//        Circle circle1 = new Circle("Red", 5);
//        Console.WriteLine(circle1);

//        Rectangle rect1 = new Rectangle("Blue", 4, 6);

//        Shape shape1 = new Circle("Green", 3);
//        Shape shape2 = new Rectangle("Yellow", 2, 8);

//        Console.WriteLine(circle1.Describe());
//        Console.WriteLine(rect1.Describe());
//        Console.WriteLine(shape1.Describe());
//        Console.WriteLine(shape2.Describe());

//        List<Shape> shapes = new List<Shape>()
//        {
//            new Circle("Red", 5),
//            new Rectangle("Blue", 4, 6),
//            new Triangle("Green", 3, 4, 5),
//            new Circle("Yellow", 2),
//            new Rectangle("Black", 10, 3),
//            new Triangle("White", 6, 8, 10)
//        };

//        foreach (Shape s in shapes)
//        {
//            Console.WriteLine($"Area: {s.Area()}, Perimeter: {s.Perimeter()}");
//        }
//    }
//}