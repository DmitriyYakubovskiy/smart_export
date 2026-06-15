FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["smart_export.sln", "./"]
COPY ["smart_export/smart_export.csproj", "smart_export/"]
RUN dotnet restore "smart_export/smart_export.csproj"

COPY . .
WORKDIR /src/smart_export
RUN dotnet publish "smart_export.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "smart_export.dll"]
