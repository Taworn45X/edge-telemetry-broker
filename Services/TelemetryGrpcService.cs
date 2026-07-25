using Grpc.Core;
using EdgeTelemetryBroker.Protos;
using System.Collections.Concurrent;

namespace EdgeTelemetryBroker.Services;

public class TelemetryGrpcService : TelemetryBroker.TelemetryBrokerBase
{
    private static readonly ConcurrentBag<TelemetryRequest> TelemetryStore = new();
    private readonly ILogger<TelemetryGrpcService> _logger;

    public TelemetryGrpcService(ILogger<TelemetryGrpcService> logger)
    {
        _logger = logger;
    }

    public override Task<TelemetryResponse> SendTelemetry(TelemetryRequest request, ServerCallContext context)
    {
        _logger.LogInformation("gRPC Received from {DeviceId}: CPU {Cpu}%, Temp {Temp}°C", 
            request.DeviceId, request.CpuUsagePercent, request.CpuTempCelsius);

        TelemetryStore.Add(request);

        return Task.FromResult(new TelemetryResponse
        {
            Success = true,
            Message = "Telemetry ingested successfully via gRPC",
            ServerTimeMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        });
    }

    public override async Task<TelemetrySummaryResponse> StreamTelemetry(IAsyncStreamReader<TelemetryRequest> requestStream, ServerCallContext context)
    {
        int count = 0;
        await foreach (var request in requestStream.ReadAllAsync())
        {
            count++;
            TelemetryStore.Add(request);
        }

        _logger.LogInformation("gRPC Stream finished. Total ingested: {Count}", count);

        return new TelemetrySummaryResponse
        {
            TotalReceived = count,
            Success = true,
            SummaryMessage = $"Streamed {count} telemetry frames successfully"
        };
    }

    public static IEnumerable<TelemetryRequest> GetLatestRecords() => TelemetryStore.Take(100);
}
