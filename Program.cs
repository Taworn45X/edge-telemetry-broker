using EdgeTelemetryBroker.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Services
builder.Services.AddGrpc();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");

// Map gRPC Service
app.MapGrpcService<TelemetryGrpcService>();

// Map REST API Endpoints for Web Dashboard Query
app.MapGet("/", () => "Edge Telemetry Broker (gRPC & REST) is running.");
app.MapGet("/api/metrics/latest", () => Results.Ok(TelemetryGrpcService.GetLatestRecords()));
app.MapGet("/health", () => Results.Ok(new { status = "healthy", time = DateTime.UtcNow }));

app.Run();
