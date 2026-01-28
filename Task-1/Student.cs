using System;

namespace Task_1;

public class Student : Person
{
    public void Study()
    {
        Console.WriteLine("I am studying.");
    }

    public void ShowAge()
    {
        Console.WriteLine($"I am {Age} years old.");
    }
}
