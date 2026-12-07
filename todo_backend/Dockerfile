FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY todo_backend.csproj ./
RUN dotnet restore todo_backend.csproj

COPY . .
RUN dotnet publish todo_backend.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
EXPOSE 8080

ENTRYPOINT ["dotnet", "todo_backend.dll"]