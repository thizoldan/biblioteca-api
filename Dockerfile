FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY Biblioteca.Api/Biblioteca.Api.csproj Biblioteca.Api/
COPY Biblioteca.Application/Biblioteca.Application.csproj Biblioteca.Application/
COPY Biblioteca.Domain/Biblioteca.Domain.csproj Biblioteca.Domain/
COPY Biblioteca.Infrastructure/Biblioteca.Infrastructure.csproj Biblioteca.Infrastructure/
RUN dotnet restore Biblioteca.Api/Biblioteca.Api.csproj

COPY . .
RUN dotnet publish Biblioteca.Api/Biblioteca.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0-alpine AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Biblioteca.Api.dll"]