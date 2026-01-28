# ---------- BUILD STAGE ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files first (layer caching)
COPY src/TaskTracker.API/TaskTracker.API.csproj src/TaskTracker.API/
COPY src/TaskTracker.Application/TaskTracker.Application.csproj src/TaskTracker.Application/
COPY src/TaskTracker.Domain/TaskTracker.Domain.csproj src/TaskTracker.Domain/
COPY src/TaskTracker.Infrastructure/TaskTracker.Infrastructure.csproj src/TaskTracker.Infrastructure/

RUN dotnet restore src/TaskTracker.API/TaskTracker.API.csproj

# Copy the rest of the source
COPY . .

RUN dotnet publish src/TaskTracker.API/TaskTracker.API.csproj \
    -c Release \
    -o /app/publish

# ---------- RUNTIME STAGE ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:5041
EXPOSE 5041

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "TaskTracker.API.dll"]
