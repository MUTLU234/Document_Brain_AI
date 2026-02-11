# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["src/DocuBrainAI.API/DocuBrainAI.API.csproj", "DocuBrainAI.API/"]
COPY ["src/DocuBrainAI.Infrastructure/DocuBrainAI.Infrastructure.csproj", "DocuBrainAI.Infrastructure/"]
COPY ["src/DocuBrainAI.Application/DocuBrainAI.Application.csproj", "DocuBrainAI.Application/"]
COPY ["src/DocuBrainAI.Domain/DocuBrainAI.Domain.csproj", "DocuBrainAI.Domain/"]

RUN dotnet restore "DocuBrainAI.API/DocuBrainAI.API.csproj"

# Copy all source files
COPY src/ .

# Build the application
WORKDIR "/src/DocuBrainAI.API"
RUN dotnet build "DocuBrainAI.API.csproj" -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish "DocuBrainAI.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

EXPOSE 8080

COPY --from=publish /app/publish .

# Create directories for uploads and logs
RUN mkdir -p /app/uploads /app/logs && chmod -R 777 /app/uploads /app/logs

HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "DocuBrainAI.API.dll"]
