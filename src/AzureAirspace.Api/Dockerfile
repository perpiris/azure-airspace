# Build context is the repository root: the build needs global.json, Directory.Build.props and Directory.Packages.props.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/AzureAirspace.Api/AzureAirspace.Api.csproj src/AzureAirspace.Api/
COPY src/AzureAirspace.Application/AzureAirspace.Application.csproj src/AzureAirspace.Application/
COPY src/AzureAirspace.Domain/AzureAirspace.Domain.csproj src/AzureAirspace.Domain/
COPY src/AzureAirspace.Infrastructure/AzureAirspace.Infrastructure.csproj src/AzureAirspace.Infrastructure/
RUN dotnet restore src/AzureAirspace.Api/AzureAirspace.Api.csproj

COPY src/ src/
RUN dotnet publish src/AzureAirspace.Api/AzureAirspace.Api.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "AzureAirspace.Api.dll"]
