# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["Ventify.csproj", "./"]
RUN dotnet restore "Ventify.csproj"

COPY . .
RUN dotnet publish "Ventify.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Ensure the Data directory exists for SQLite on Linux
RUN mkdir -p /app/Data

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# Bind to Render's dynamic PORT environment variable (falls back to 8080)
CMD ["sh", "-c", "dotnet Ventify.dll --urls http://0.0.0.0:${PORT:-8080}"]