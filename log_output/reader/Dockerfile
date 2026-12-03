FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY LogReader.csproj .
RUN dotnet restore LogReader.csproj

COPY . .
RUN dotnet publish LogReader.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "LogReader.dll"]
