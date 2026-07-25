FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["edge-telemetry-broker.csproj", "./"]
RUN dotnet restore "edge-telemetry-broker.csproj"
COPY . .
RUN dotnet publish "edge-telemetry-broker.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 5000
EXPOSE 5001
ENV ASPNETCORE_URLS=http://+:5000
ENTRYPOINT ["dotnet", "EdgeTelemetryBroker.dll"]
