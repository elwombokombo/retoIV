using System.Text.Json;
using OperativoInviernoATU.Models;

namespace OperativoInviernoATU.Services;

public class WeatherService
{
    private readonly HttpClient _client;

    public WeatherService()
    {
        _client = new HttpClient();
    }


    public async Task<WeatherResponse> GetWeather(
        string city)
    {
        try
        {
            /*
             Open-Meteo utiliza coordenadas,
             por eso en esta primera versión simulamos
             ciudades mediante valores conocidos.
            */

            var coordinates = GetCoordinates(city);

            if (coordinates == null)
            {
                return new WeatherResponse
                {
                    City = city,
                    StatusCode = 404
                };
            }


            var url =
                $"https://api.open-meteo.com/v1/forecast" +
                $"?latitude={coordinates.Value.lat}" +
                $"&longitude={coordinates.Value.lon}" +
                $"&current_weather=true";


            var response =
                await _client.GetAsync(url);


            if (!response.IsSuccessStatusCode)
            {
                return new WeatherResponse
                {
                    City = city,
                    StatusCode = (int)response.StatusCode
                };
            }


            var json =
                await response.Content.ReadAsStringAsync();


            using var document =
                JsonDocument.Parse(json);


            var temperature =
                document.RootElement
                .GetProperty("current_weather")
                .GetProperty("temperature")
                .GetDouble();


            var weatherCode =
                document.RootElement
                .GetProperty("current_weather")
                .GetProperty("weathercode")
                .GetInt32();


            return new WeatherResponse
            {
                City = city,
                Temperature = temperature,
                IsRaining = weatherCode >= 50,
                StatusCode = 200
            };

        }
        catch
        {
            return new WeatherResponse
            {
                City = city,
                StatusCode = 500
            };
        }
    }


    private (double lat, double lon)? GetCoordinates(
        string city)
    {
        return city switch
        {
            "Montevideo" => (-34.9011, -56.1645),
            "Salto" => (-31.3833, -57.9667),
            "Paysandu" => (-32.3214, -58.0756),
            "Las Piedras" => (-34.7302, -56.2189),
            "Rivera" => (-30.9053, -55.5508),
            "Maldonado" => (-34.9000, -54.9500),
            "Tacuarembo" => (-31.7169, -55.9811),

            _ => null
        };
    }
}