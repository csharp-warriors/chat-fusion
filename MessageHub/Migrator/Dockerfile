FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["MessageHub/Migrator/ChatFusion.MessageHub.Migrator.csproj", "MessageHub/Migrator/"]
COPY ["MessageHub/Data/ChatFusion.MessageHub.Data.csproj", "MessageHub/Data/"]
COPY ["Shared/ChatFusion.Shared.csproj", "Shared/"]
RUN dotnet restore MessageHub/Migrator/ChatFusion.MessageHub.Migrator.csproj
COPY Shared/ Shared/
COPY MessageHub/Data/ MessageHub/Data/
COPY MessageHub/Migrator/ MessageHub/Migrator/
RUN dotnet publish MessageHub/Migrator/ChatFusion.MessageHub.Migrator.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
USER $APP_UID
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ChatFusion.MessageHub.Migrator.dll"]
