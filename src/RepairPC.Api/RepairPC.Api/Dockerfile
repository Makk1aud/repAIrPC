FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["RepairPC.Shared/RepairPC.Shared.csproj", "RepairPC.Shared/"]
COPY ["RepairPC.Api/RepairPC.Api.csproj", "RepairPC.Api/"]
COPY ["RepairPC.Domain/RepairPC.Domain.csproj", "RepairPC.Domain/"]
COPY ["RepairPC.Application.Contracts/RepairPC.Application.Contracts.csproj", "RepairPC.Application.Contracts/"]
COPY ["RepairPC.DataAccess/RepairPC.DataAccess.csproj", "RepairPC.DataAccess/"]
COPY ["RepairPC.Infrastructure/RepairPC.Infrastructure.csproj", "RepairPC.Infrastructure/"]
COPY ["RepairPC.Application.Interfaces/RepairPC.Application.Interfaces.csproj", "RepairPC.Application.Interfaces/"]
COPY ["RepairPC.Application/RepairPC.Application.csproj", "RepairPC.Application/"]
RUN dotnet restore "RepairPC.Api/RepairPC.Api.csproj"
COPY . .
WORKDIR "/src/RepairPC.Api"
RUN dotnet build "./RepairPC.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./RepairPC.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "RepairPC.Api.dll"]
