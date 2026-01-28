using System;

namespace Task_2;

public class Rectangle : Shape
{
    private double _width;
    private double _height;

    public Rectangle(double x, double y, double width, double height) : base(x, y)
    {
        _width = width;
        _height = height;
    }

    public override double Area()
    {
        return _width * _height;
    }

    public override double Perimeter()
    {
        return 2 * (_width + _height);
    }
}
