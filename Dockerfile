# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore first to leverage Docker layer caching
COPY ["src/SILA.Web/SILA.Web.csproj", "src/SILA.Web/"]
RUN dotnet restore "src/SILA.Web/SILA.Web.csproj"

# Copy web source and publish Release build
COPY ["src/SILA.Web/", "src/SILA.Web/"]
WORKDIR /src/src/SILA.Web
RUN dotnet publish "SILA.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/uploads/logos /app/wwwroot/uploads/verification

ENTRYPOINT ["dotnet", "SILA.Web.dll"]
