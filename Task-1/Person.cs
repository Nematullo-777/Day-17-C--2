using System;

namespace Task_1;

public class Person
{
    public int Age { get; set; }

    public Person()
    {
        Age = 0;
    }

    public void Great()
    {
        Console.WriteLine($"Hello, I am {Age} years old.");
    }

    public void SetAge(int age)
    {
        Age = age;
    }
}
