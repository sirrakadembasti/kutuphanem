# Derleme: docker build -t kanvas-kutuphane .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish KanvasKutuphane.Web/KanvasKutuphane.Web.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Veritabanı imajın dışında, /data biriminde tutulur.
RUN mkdir /data && chown $APP_UID /data
ENV ConnectionStrings__DefaultConnection="Data Source=/data/library.db"
VOLUME /data

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "KanvasKutuphane.Web.dll"]
