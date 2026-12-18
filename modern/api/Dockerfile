FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY JunctionLms.Contracts/JunctionLms.Contracts.csproj JunctionLms.Contracts/
COPY JunctionLms.MySql/JunctionLms.MySql.csproj JunctionLms.MySql/
COPY JunctionLms.Api/JunctionLms.Api.csproj JunctionLms.Api/
RUN dotnet restore JunctionLms.Api/JunctionLms.Api.csproj
COPY JunctionLms.Contracts/ JunctionLms.Contracts/
COPY JunctionLms.MySql/ JunctionLms.MySql/
COPY JunctionLms.Api/ JunctionLms.Api/
WORKDIR /src/JunctionLms.Api
RUN dotnet publish JunctionLms.Api.csproj -c Release --no-restore -o /app/publish
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet","JunctionLms.Api.dll"]
