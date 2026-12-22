FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY HealthcareReporting/HealthcareReporting.csproj ./HealthcareReporting/
RUN dotnet restore HealthcareReporting/HealthcareReporting.csproj

COPY HealthcareReporting/ ./HealthcareReporting/
RUN dotnet publish HealthcareReporting/HealthcareReporting.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
USER $APP_UID
ENTRYPOINT ["dotnet", "HealthcareReporting.dll"]
