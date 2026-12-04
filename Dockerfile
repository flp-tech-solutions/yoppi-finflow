# Yoppi FinFlow: build multi-stage em .NET 10. Contexto = raiz do repositorio.
#   docker build -t yoppi-finflow .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY nuget.config ./
COPY src/FinFlow.Domain/FinFlow.Domain.csproj src/FinFlow.Domain/
COPY src/FinFlow.Infrastructure/FinFlow.Infrastructure.csproj src/FinFlow.Infrastructure/
COPY src/FinFlow.Application/FinFlow.Application.csproj src/FinFlow.Application/
COPY src/FinFlow.Web/FinFlow.Web.csproj src/FinFlow.Web/
RUN dotnet restore src/FinFlow.Web/FinFlow.Web.csproj
COPY src/ src/
RUN dotnet publish src/FinFlow.Web/FinFlow.Web.csproj -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
# curl: usado pelo healthcheck do docker-compose (/health).
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /app/uploads /app/logs && chown -R $APP_UID /app/uploads /app/logs
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    Storage__LocalPath=/app/uploads
EXPOSE 8080
COPY --from=build /app/publish ./
# Usuario sem privilegios que ja vem na imagem oficial.
USER $APP_UID
ENTRYPOINT ["dotnet", "FinFlow.Web.dll"]
