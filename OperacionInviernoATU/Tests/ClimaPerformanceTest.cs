using System.Diagnostics;
using NBomber.CSharp;
using OperativoInviernoATU.Configuration;
using OperativoInviernoATU.Metrics;
using OperativoInviernoATU.Reportes;
using OperativoInviernoATU.Services;

namespace OperativoInviernoATU.Tests;

public static class ClimaPerformanceTest
{
    public static void Run()
    {
        var weatherService = new WeatherService();

        var metrics = new TestMetrics();

        var random = new Random();

        var scenario = Scenario.Create(
            "Consulta clima ATU",
            async context =>
            {
                var city = TestConfiguration.Cities[
                    random.Next(TestConfiguration.Cities.Length)
                ];

                var watch = Stopwatch.StartNew();

                var weather = await weatherService.GetWeather(city);

                watch.Stop();

                lock (metrics)
                {
                    metrics.TotalRequests++;

                    metrics.Latencies.Add(
                        watch.Elapsed.TotalMilliseconds
                    );

                    if (!metrics.Cities.ContainsKey(city))
                        metrics.Cities[city] = 0;

                    metrics.Cities[city]++;
                }

                if (weather.StatusCode != 200)
                {
                    lock (metrics)
                    {
                        metrics.Failures++;
                    }

                    return Response.Fail(
                        message: $"Error consultando {city}"
                    );
                }

                lock (metrics)
                {
                    metrics.Success++;
                }

                var crocancia =
                    CrocanciaCalculator.Calculate(
                        weather.Temperature,
                        weather.IsRaining
                    );

                if (
                    CrocanciaCalculator.ShouldIncreaseProduction(
                        weather.Temperature,
                        weather.IsRaining
                    )
                )
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine(
                        $"🔥 {city,-12} | Temp: {weather.Temperature,5:F1}°C | " +
                        $"Lluvia: {(weather.IsRaining ? "Sí" : "No"),3} | " +
                        $"Crocancia: {crocancia:F1}"
                    );

                    Console.ResetColor();
                }

                return Response.Ok(sizeBytes: 1);
            });

        scenario = scenario.WithLoadSimulations(

            Simulation.Inject(
                rate: TestConfiguration.VirtualUsers,

                interval: TimeSpan.FromSeconds(
                    TestConfiguration.RequestIntervalSeconds
                ),

                during: TimeSpan.FromMinutes(
                    TestConfiguration.TestDurationMinutes
                )
            )
        );

        NBomberRunner
            .RegisterScenarios(scenario)
            .Run();


        // ==========
        // Métricas finales
        // ==========

        if (metrics.Latencies.Count > 0)
        {
            metrics.AverageLatency =
                metrics.Latencies.Average();

            metrics.P95Latency =
                metrics.Latencies
                    .OrderBy(x => x)
                    .ElementAt(
                        (int)(metrics.Latencies.Count * 0.95)
                    );
        }

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("        MÉTRICAS OPERATIVO ATU");
        Console.WriteLine("========================================");
        Console.WriteLine($"Total Requests : {metrics.TotalRequests}");
        Console.WriteLine($"Exitosas       : {metrics.Success}");
        Console.WriteLine($"Fallidas       : {metrics.Failures}");
        Console.WriteLine($"Latencia Media : {metrics.AverageLatency:F2} ms");
        Console.WriteLine($"P95            : {metrics.P95Latency:F2} ms");
        Console.WriteLine();

        Console.WriteLine("Consultas por ciudad:");

        foreach (var ciudad in metrics.Cities.OrderByDescending(x => x.Value))
        {
            Console.WriteLine(
                $"{ciudad.Key,-15} {ciudad.Value}"
            );
        }


        try
        {
            DashboardGenerator.Generate(metrics);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine();
            Console.WriteLine("Dashboard generado correctamente.");
            Console.WriteLine("Abrir:");
            Console.WriteLine("Reportes/dashboard.html");

            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine();
            Console.WriteLine("No fue posible generar el dashboard.");
            Console.WriteLine(ex.Message);

            Console.ResetColor();
        }
    }
}