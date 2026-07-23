using OperativoInviernoATU.Tests;

namespace OperativoInviernoATU;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=====================================");
        Console.WriteLine(" Operativo Invierno ATU");
        Console.WriteLine(" Pruebas de Performance Climáticas");
        Console.WriteLine("=====================================");

        ClimaPerformanceTest.Run();

        Console.WriteLine("\nPrueba finalizada.");
    }
}