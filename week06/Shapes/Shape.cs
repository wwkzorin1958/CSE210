using System.Diagnostics.Contracts;

public class Shape
{
    public string _name { get; set; }
    public string _color { get; set; } = string.Empty;
    public virtual double GetArea()
    {
        return 0f;
    }
}