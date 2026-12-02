using System.Dynamic;

public class Rectangle : Shape
{
    public double _length { get; set; }
    public double _width { get; set; }

    public override double GetArea()
    {
        return _length * _width;
    }
}