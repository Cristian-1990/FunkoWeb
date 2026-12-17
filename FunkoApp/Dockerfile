
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["FunkoApp.Shared/FunkoApp.Shared.csproj", "FunkoApp.Shared/"]
COPY ["FunkoApp/FunkoApp.csproj", "FunkoApp/"]
RUN dotnet restore FunkoApp/FunkoApp.csproj
COPY . .
RUN dotnet publish FunkoApp/FunkoApp.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS ejecucion
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/uploads \
    && useradd --create-home --uid 10001 appuser \
    && mkdir -p /home/appuser/.aspnet/DataProtection-Keys \
    && chown -R appuser:appuser /app /home/appuser/.aspnet
USER appuser
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
HEALTHCHECK --interval=10s --timeout=3s --start-period=15s --retries=3 \
    CMD curl -fsS http://localhost:8080/health || exit 1
ENTRYPOINT ["dotnet", "FunkoApp.dll"]