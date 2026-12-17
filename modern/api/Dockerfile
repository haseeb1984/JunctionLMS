# Build from the modern/api directory:
# docker build -f modern/api/Dockerfile modern/api
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY JunctionLms.Api/JunctionLms.Api.csproj JunctionLms.Api/
RUN dotnet restore JunctionLms.Api/JunctionLms.Api.csproj

COPY JunctionLms.Api/ JunctionLms.Api/
WORKDIR /src/JunctionLms.Api
RUN dotnet publish JunctionLms.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
USER $APP_UID

ENTRYPOINT ["dotnet", "JunctionLms.Api.dll"]
