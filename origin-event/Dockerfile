# ---------- Stage 1: build the API ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY EventManagement.sln ./
COPY src/EventManagement.Domain/*.csproj src/EventManagement.Domain/
COPY src/EventManagement.Application/*.csproj src/EventManagement.Application/
COPY src/EventManagement.Infrastructure/*.csproj src/EventManagement.Infrastructure/
COPY src/EventManagement.API/*.csproj src/EventManagement.API/
RUN dotnet restore EventManagement.sln

COPY src/ src/
RUN dotnet publish src/EventManagement.API/EventManagement.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---------- Stage 2: runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# SQLite fallback works out of the box in the container; for production
# switch Database:Provider to SqlServer and pass a connection string via env vars.
ENV ASPNETCORE_URLS=http://+:8080     Database__Provider=Sqlite     ConnectionStrings__Sqlite="Data Source=/app/data/eventmanagement.db"
RUN mkdir -p /app/data

EXPOSE 8080
ENTRYPOINT ["dotnet", "EventManagement.API.dll"]
