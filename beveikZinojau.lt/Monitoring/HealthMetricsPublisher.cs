using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace beveikZinojau.lt.Monitoring;

public sealed class HealthMetricsPublisher : IHealthCheckPublisher
{
    private readonly ConcurrentDictionary<string, int> _status = new();

    public HealthMetricsPublisher(IMeterFactory meterFactory)
    {
        Meter meter = meterFactory.Create(GameMetrics.MeterName);
        meter.CreateObservableGauge(
            "health.check.status",
            () => _status.Select(kv => new Measurement<int>(kv.Value, new KeyValuePair<string, object?>("check", kv.Key))),
            description: "1 = healthy, 0 = degraded or unhealthy");
    }

    public Task PublishAsync(HealthReport report, CancellationToken cancellationToken)
    {
        foreach (var (name, entry) in report.Entries)
            _status[name] = entry.Status == HealthStatus.Healthy ? 1 : 0;
        return Task.CompletedTask;
    }
}
