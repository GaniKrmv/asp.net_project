
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["TaskTrackerAPI.csproj", "./"]
RUN dotnet restore "TaskTrackerAPI.csproj"

COPY . .
RUN dotnet build "TaskTrackerAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TaskTrackerAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskTrackerAPI.dll"]
