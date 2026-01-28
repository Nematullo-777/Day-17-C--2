using System;

namespace Task_2;

public class Shape : Location
{
    public Shape(double x, double y) : base(x, y){}

    public string ToString()
    {
        return "This is a shape.";
    }

    public virtual double Area()
    {
        return 0;
    }

    public virtual double Perimeter()
    {
        return 0;
    }
}
