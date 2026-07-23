namespace OperativoInviernoATU.Metrics;

public static class CrocanciaCalculator
{

    public static double Calculate(
        double temperature,
        bool raining)
    {
        double score = 0;


        if (raining)
        {
            score += 50;
        }


        if (temperature < 15)
        {
            score += (15 - temperature) * 5;
        }


        return Math.Round(score,2);
    }


    public static bool ShouldIncreaseProduction(
        double temperature,
        bool raining)
    {
        return raining && temperature < 15;
    }
}