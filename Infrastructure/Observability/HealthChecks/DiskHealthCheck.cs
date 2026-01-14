using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.IO;

namespace Infrastructure.Observability.HealthChecks;

/// <summary>
/// Health check for disk space
/// </summary>
public class DiskHealthCheck : IHealthCheck
{
    private readonly double _minFreeSpacePercent;

    public DiskHealthCheck(double minFreeSpacePercent = 20.0)
    {
        _minFreeSpacePercent = minFreeSpacePercent;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var drive = new DriveInfo(Path.GetPathRoot(Environment.CurrentDirectory) ?? "/");
            
            if (!drive.IsReady)
            {
                return Task.FromResult(HealthCheckResult.Unhealthy("Drive is not ready"));
            }

            var totalSpace = drive.TotalSize;
            var freeSpace = drive.AvailableFreeSpace;
            var usedSpace = totalSpace - freeSpace;
            var freeSpacePercent = (freeSpace / (double)totalSpace) * 100;

            var data = new Dictionary<string, object>
            {
                ["TotalSpaceBytes"] = totalSpace,
                ["TotalSpaceGB"] = totalSpace / 1024.0 / 1024.0 / 1024.0,
                ["FreeSpaceBytes"] = freeSpace,
                ["FreeSpaceGB"] = freeSpace / 1024.0 / 1024.0 / 1024.0,
                ["UsedSpaceBytes"] = usedSpace,
                ["UsedSpaceGB"] = usedSpace / 1024.0 / 1024.0 / 1024.0,
                ["FreeSpacePercent"] = freeSpacePercent,
                ["MinFreeSpacePercent"] = _minFreeSpacePercent,
                ["DriveName"] = drive.Name
            };

            if (freeSpacePercent < _minFreeSpacePercent)
            {
                return Task.FromResult(HealthCheckResult.Unhealthy(
                    $"Disk space is low: {freeSpacePercent:F2}% free (min: {_minFreeSpacePercent}%)",
                    data: data
                ));
            }

            if (freeSpacePercent < _minFreeSpacePercent * 1.5)
            {
                return Task.FromResult(HealthCheckResult.Degraded(
                    $"Disk space is getting low: {freeSpacePercent:F2}% free",
                    data: data
                ));
            }

            return Task.FromResult(HealthCheckResult.Healthy(
                $"Disk space is adequate: {freeSpacePercent:F2}% free",
                data: data
            ));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(
                "Disk health check failed",
                ex
            ));
        }
    }
}
