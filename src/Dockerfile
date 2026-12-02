FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/LabDesk.API/LabDesk.API.csproj", "src/LabDesk.API/"]
COPY ["src/LabDesk.Application/LabDesk.Application.csproj", "src/LabDesk.Application/"]
COPY ["src/LabDesk.Domain/LabDesk.Domain.csproj", "src/LabDesk.Domain/"]
COPY ["src/LabDesk.Infrastructure/LabDesk.Infrastructure.csproj", "src/LabDesk.Infrastructure/"]
RUN dotnet restore "src/LabDesk.API/LabDesk.API.csproj"

COPY . .
WORKDIR "/src/src/LabDesk.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LabDesk.API.dll"]