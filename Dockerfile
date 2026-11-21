FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Modsen Edu/Modsen Edu.csproj", "./"]
RUN dotnet restore "Modsen Edu.csproj"

COPY ["Modsen Edu/", "./"]
RUN dotnet publish "Modsen Edu.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Папка для файлов и права для пользователя приложения.
RUN mkdir -p /app/assets && chown -R $APP_UID:$APP_UID /app/assets
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "Modsen Edu.dll"]