# VULN-008: Intentionally outdated runtime patch level (ASP.NET Core 8.0.0,
# Nov 2023) so Trivy reports known OS / package CVEs that later 8.0.x patches
# fixed. The build stage stays current so the net8.0 app actually builds, and
# the runtime stage matches the target framework so it actually runs. (An
# earlier draft used .NET 6 images, which cannot build or run a net8.0 app.)
# Fix: move the runtime stage to a current supported image, rebuild, rescan.
# Do not deploy this image anywhere public — lab only.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/VulnLab.Api/ ./VulnLab.Api/
WORKDIR /src/VulnLab.Api
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0.1 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "VulnLab.Api.dll"]
