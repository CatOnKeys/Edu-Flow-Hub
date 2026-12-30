FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["EduFlowHub/EduFlowHub.csproj", "./"]
RUN dotnet restore "EduFlowHub.csproj"

COPY ["EduFlowHub/", "./"]
RUN dotnet publish "EduFlowHub.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Папка для файлов и права для пользователя приложения.
RUN mkdir -p /app/assets && chown -R $APP_UID:$APP_UID /app/assets
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "EduFlowHub.dll"]