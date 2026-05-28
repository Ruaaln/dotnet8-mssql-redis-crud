FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DOCKER-HW2/DOCKER-HW2.csproj", "DOCKER-HW2/"]
RUN dotnet restore "./DOCKER-HW2/DOCKER-HW2.csproj"
COPY . .
WORKDIR "/src/DOCKER-HW2"
RUN dotnet build "./DOCKER-HW2.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DOCKER-HW2.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DOCKER-HW2.dll"]