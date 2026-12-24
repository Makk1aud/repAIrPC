FROM mcr.microsoft.com/dotnet/runtime:11.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["RepairPC.Shared/RepairPC.Shared.csproj", "RepairPC.Shared/"]
COPY ["RepairPC.Domain/RepairPC.Domain.csproj", "RepairPC.Domain/"]
COPY ["RepairPC.Application.Interfaces/RepairPC.Application.Interfaces.csproj", "RepairPC.Application.Interfaces/"]
COPY ["RepairPC.DataAccess/RepairPC.DataAccess.csproj", "RepairPC.DataAccess/"]
COPY ["RepairPC.Infrastructure/RepairPC.Infrastructure.csproj", "RepairPC.Infrastructure/"]
COPY ["RepairPC.RequestProcessingService/RepairPC.RequestProcessingService.csproj", "RepairPC.RequestProcessingService/"]
RUN dotnet restore "RepairPC.RequestProcessingService/RepairPC.RequestProcessingService.csproj"
COPY . .
WORKDIR "/src/RepairPC.RequestProcessingService"
RUN dotnet build "./RepairPC.RequestProcessingService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./RepairPC.RequestProcessingService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RepairPC.RequestProcessingService.dll"]
