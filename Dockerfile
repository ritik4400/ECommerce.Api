
# ==========================================
# Stage 1: Build the application
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file and restore dependencies
COPY ECommerce.Api.csproj ./

RUN dotnet restore ECommerce.Api.csproj

# Copy the remaining source code
COPY . .

# Publish application
RUN dotnet publish ECommerce.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false


# ==========================================
# Stage 2: Production runtime
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# ASP.NET Core listens on port 8080
ENV ASPNETCORE_HTTP_PORTS=8080

# Copy published application from build stage
COPY --from=build /app/publish .

# Run as non-root user
USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "ECommerce.Api.dll"]
