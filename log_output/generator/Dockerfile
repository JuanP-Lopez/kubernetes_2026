FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY LogGenerator.csproj .
RUN dotnet restore LogGenerator.csproj

COPY . .
RUN dotnet publish LogGenerator.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "LogGenerator.dll"]
