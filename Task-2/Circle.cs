using System;

namespace Task_2;

public class Circle : Shape
{
    private double _radius;

    public Circle(double x, double y, double radius) : base(x, y)
    {
        _radius = radius;
    }

    public override double Area()
    {
        return Math.PI * _radius * _radius;
    }

    public override double Perimeter()
    {
        return 2 * Math.PI * _radius;
    }
}
