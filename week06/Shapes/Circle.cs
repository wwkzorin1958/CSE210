
public class Circle : Shape
{
    public double _radius { get; set; }

    public override double GetArea()
    {
        return Math.PI * _radius * _radius;
    }
}