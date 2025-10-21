# Use the official .NET 8 SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY CycleTech/CycleTechAPI.csproj ./CycleTech/
RUN dotnet restore ./CycleTech/CycleTechAPI.csproj

# Copy the rest of the source code
COPY CycleTech/. ./CycleTech/
WORKDIR /src/CycleTech

# Build the application
RUN dotnet publish CycleTechAPI.csproj -c Release -o /app/publish

# Use the official .NET 8 ASP.NET runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Expose port 80 for the web API
EXPOSE 80

# Set environment variables if needed (uncomment and edit as required)
# ENV ASPNETCORE_ENVIRONMENT=Production

# Start the application
ENTRYPOINT ["dotnet", "CycleTechAPI.dll"]