namespace EdgeTelemetryBroker.Models;

public class TelemetryRecord
{
    public string DeviceId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public double CpuUsagePercent { get; set; }
    public double CpuTempCelsius { get; set; }
    public double RamUsagePercent { get; set; }
    public int ActiveFps { get; set; }
    public string StatusMsg { get; set; } = string.Empty;
}
