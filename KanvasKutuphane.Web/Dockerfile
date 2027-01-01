# Preview ASP.NET Core runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0-preview AS base
WORKDIR /app
EXPOSE 80

# Preview SDK for building
FROM mcr.microsoft.com/dotnet/sdk:9.0-preview AS build
WORKDIR /src

# Copy and restore
COPY . .
RUN dotnet restore "KanvasKutuphane.Web.csproj"

# Publish for release
RUN dotnet publish "KanvasKutuphane.Web.csproj" -c Release -o /app/publish

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "KanvasKutuphane.Web.csproj"]