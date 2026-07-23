namespace OperativoInviernoATU.Configuration;

public static class TestConfiguration
{
    public const string WeatherApiUrl =
        "https://api.open-meteo.com/v1/forecast";

    public const int VirtualUsers = 100;

    public const int TestDurationMinutes = 2;

    public const int RequestIntervalSeconds = 5;

    public static readonly string[] Cities =
    {
        "Montevideo",
        "Salto",
        "Paysandu",
        "Las Piedras",
        "Rivera",
        "Maldonado",
        "Tacuarembo",
        "Montefideo",
        "Paysandoom"
    };
}