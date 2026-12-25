# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files and restore
COPY ["src/Infrastructure/Common/NET-Tutos.BuildingBlocks.Common.csproj", "src/Infrastructure/Common/"]
COPY ["src/Services/CodeRunner/NET-Tutos.CodeRunner.Domain/NET-Tutos.CodeRunner.Domain.csproj", "src/Services/CodeRunner/NET-Tutos.CodeRunner.Domain/"]
COPY ["src/Services/CodeRunner/NET-Tutos.CodeRunner.Application/NET-Tutos.CodeRunner.Application.csproj", "src/Services/CodeRunner/NET-Tutos.CodeRunner.Application/"]
COPY ["src/Services/CodeRunner/NET-Tutos.CodeRunner.Infrastructure/NET-Tutos.CodeRunner.Infrastructure.csproj", "src/Services/CodeRunner/NET-Tutos.CodeRunner.Infrastructure/"]
COPY ["src/Services/CodeRunner/NET-Tutos.CodeRunner.Worker/NET-Tutos.CodeRunner.Worker.csproj", "src/Services/CodeRunner/NET-Tutos.CodeRunner.Worker/"]
COPY ["src/Services/CodeRunner/NET-Tutos.CodeRunner.API/NET-Tutos.CodeRunner.API.csproj", "src/Services/CodeRunner/NET-Tutos.CodeRunner.API/"]

RUN dotnet restore "src/Services/CodeRunner/NET-Tutos.CodeRunner.API/NET-Tutos.CodeRunner.API.csproj" \
    && dotnet restore "src/Services/CodeRunner/NET-Tutos.CodeRunner.Worker/NET-Tutos.CodeRunner.Worker.csproj"

# Copy full source and publish API + isolated sandbox worker
COPY . .
WORKDIR "/src/src/Services/CodeRunner/NET-Tutos.CodeRunner.API"
RUN dotnet publish "NET-Tutos.CodeRunner.API.csproj" -c Release -o /app/publish /p:UseAppHost=false
WORKDIR "/src/src/Services/CodeRunner/NET-Tutos.CodeRunner.Worker"
RUN dotnet publish "NET-Tutos.CodeRunner.Worker.csproj" -c Release -o /app/worker /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV CodeRunner__UseSubprocessIsolation=true
ENV CodeRunner__WorkerPath=/app/worker/NET-Tutos.CodeRunner.Worker.dll
COPY --from=build /app/publish .
COPY --from=build /app/worker ./worker
USER $APP_UID
ENTRYPOINT ["dotnet", "NET-Tutos.CodeRunner.API.dll"]
