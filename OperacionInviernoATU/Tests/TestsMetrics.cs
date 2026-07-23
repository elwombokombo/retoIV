namespace OperativoInviernoATU.Metrics;

public class TestMetrics
{
    public int TotalRequests { get; set; }

    public int Success { get; set; }

    public int Failures { get; set; }

    public double AverageLatency { get; set; }

    public double P95Latency { get; set; }


    public Dictionary<string,int> Cities { get; set; } = new();


    public List<double> Latencies { get; set; } = new();
}