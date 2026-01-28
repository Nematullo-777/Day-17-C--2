using Task_2;

Shape circle = new Circle(0, 0, 5);
Shape rectangle = new Rectangle(0, 0, 4, 6);

Console.WriteLine(circle.ToString());
Console.WriteLine($"Circle Area: {circle.Area()}");
Console.WriteLine($"Circle Perimeter: {circle.Perimeter()}");

Console.WriteLine();

Console.WriteLine(rectangle.ToString());
Console.WriteLine($"Rectangle Area: {rectangle.Area()}");
Console.WriteLine($"Rectangle Perimeter: {rectangle.Perimeter()}");