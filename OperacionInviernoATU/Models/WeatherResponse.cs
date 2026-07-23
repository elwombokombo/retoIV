namespace OperativoInviernoATU.Models;

public class WeatherResponse
{
    public string City { get; set; } = "";

    public double Temperature { get; set; }

    public bool IsRaining { get; set; }

    public int StatusCode { get; set; }
}