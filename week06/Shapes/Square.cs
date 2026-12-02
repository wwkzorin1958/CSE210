public class Square : Shape
{
    public double _side { get; set; }

    public override double GetArea()
    {
        return _side * _side;
    }
}