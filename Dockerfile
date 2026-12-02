FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# 1. Copiar primero los .csproj de todas las capas para optimizar la caché de restore
COPY ["OmniReserve.Api/OmniReserve.Api.csproj", "OmniReserve.Api/"]
COPY ["OmniReserve.Application/OmniReserve.Application.csproj", "OmniReserve.Application/"]
COPY ["OmniReserve.Domain/OmniReserve.Domain.csproj", "OmniReserve.Domain/"]
COPY ["OmniReserve.Infrastructure/OmniReserve.Infrastructure.csproj", "OmniReserve.Infrastructure/"]

# 2. Restaurar dependencias desde el proyecto de entrada
RUN dotnet restore "OmniReserve.Api/OmniReserve.Api.csproj"

# 3. Copiar el resto del código y compilar en Release
COPY . .
WORKDIR "/src/OmniReserve.Api"
RUN dotnet build "OmniReserve.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "OmniReserve.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OmniReserve.Api.dll"]