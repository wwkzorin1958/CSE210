using System;

class Program
{
    static void Main(string[] args)
    {
        List<Shape> shapes = new List<Shape>
        {
            new Square {_name = "Square", _color = "Red", _side = 15},
            new Rectangle {_name = "Rectangle", _color = "Yellow", _length = 14, _width = 3},
            new Circle{_name = "Circle", _color = "Green", _radius = 50}
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The area of {shape._name} is {shape.GetArea():F2}");
        }
    }
}


