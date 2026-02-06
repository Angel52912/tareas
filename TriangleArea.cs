using System;

public class TriangleAreaCalculator
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Bienvenido al calculador de área de un triángulo.");

        Console.Write("Por favor, introduce la longitud de la base del triángulo: ");
        string baseInput = Console.ReadLine();
        double triangleBase;

        while (!double.TryParse(baseInput, out triangleBase) || triangleBase <= 0)
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número positivo para la base:");
            baseInput = Console.ReadLine();
        }

        Console.Write("Por favor, introduce la altura del triángulo: ");
        string heightInput = Console.ReadLine();
        double triangleHeight;

        while (!double.TryParse(heightInput, out triangleHeight) || triangleHeight <= 0)
        {
            Console.WriteLine("Entrada inválida. Por favor, introduce un número positivo para la altura:");
            heightInput = Console.ReadLine();
        }

        double area = (triangleBase * triangleHeight) / 2;

        Console.WriteLine($"El área del triángulo con base {triangleBase} y altura {triangleHeight} es: {area}");
    }
}