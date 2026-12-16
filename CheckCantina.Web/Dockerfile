# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore NuGet dependencies using a dedicated cacheable layer
COPY CheckCantina.Web.csproj ./
RUN dotnet restore CheckCantina.Web.csproj

# Copy source code and publish release artifacts
COPY . .
RUN dotnet publish CheckCantina.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER $APP_UID
ENTRYPOINT ["dotnet", "CheckCantina.Web.dll"]
