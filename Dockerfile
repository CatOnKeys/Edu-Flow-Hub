FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["EduFlowHub/EduFlowHub.csproj", "EduFlowHub/"]
COPY ["EduFlowHub.Application/EduFlowHub.Application.csproj", "EduFlowHub.Application/"]
COPY ["EduFlowHub.Domain/EduFlowHub.Domain.csproj", "EduFlowHub.Domain/"]
COPY ["EduFlowHub.Infrastructure/EduFlowHub.Infrastructure.csproj", "EduFlowHub.Infrastructure/"]

RUN dotnet restore "EduFlowHub/EduFlowHub.csproj"

COPY ["EduFlowHub/", "EduFlowHub/"]
COPY ["EduFlowHub.Application/", "EduFlowHub.Application/"]
COPY ["EduFlowHub.Domain/", "EduFlowHub.Domain/"]
COPY ["EduFlowHub.Infrastructure/", "EduFlowHub.Infrastructure/"]

RUN dotnet publish "EduFlowHub/EduFlowHub.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

# Папка для файлов и права для пользователя приложения.
RUN mkdir -p /app/assets && chown -R $APP_UID:$APP_UID /app/assets
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "EduFlowHub.dll"]