# VULN-008: Intentionally end-of-life base images (.NET 6) so Trivy reports
# known OS / package CVEs. Fix: move both stages to supported .NET 8 images,
# rebuild, and rescan. Do not deploy this image anywhere public — lab only.
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY src/VulnLab.Api/ ./VulnLab.Api/
WORKDIR /src/VulnLab.Api
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "VulnLab.Api.dll"]
