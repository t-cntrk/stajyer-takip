FROM mcr.microsoft.com/dotnet/sdk:9.0 AS derleme
WORKDIR /kaynak
COPY StajyerTakip.Api/StajyerTakip.Api.csproj StajyerTakip.Api/
RUN dotnet restore StajyerTakip.Api/StajyerTakip.Api.csproj
COPY StajyerTakip.Api/ StajyerTakip.Api/
RUN dotnet publish StajyerTakip.Api/StajyerTakip.Api.csproj -c Release -o /uygulama --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /uygulama
COPY --from=derleme /uygulama .
RUN mkdir -p /veri/uploads && chown -R $APP_UID /veri
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "StajyerTakip.Api.dll"]
