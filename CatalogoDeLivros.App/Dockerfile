FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["CatalogoDeLivros.slnx", "./"]
COPY ["CatalogoDeLivros.App/CatalogoDeLivros.App.csproj", "CatalogoDeLivros.App/"]
COPY ["CatalogoDeLivros.Application/CatalogoDeLivros.Application.csproj", "CatalogoDeLivros.Application/"]
COPY ["CatalogoDeLivros.Domain/CatalogoDeLivros.Domain.csproj", "CatalogoDeLivros.Domain/"]
RUN dotnet restore "CatalogoDeLivros.App/CatalogoDeLivros.App.csproj"
COPY . .
WORKDIR /src/CatalogoDeLivros.App
RUN dotnet publish "CatalogoDeLivros.App.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CatalogoDeLivros.App.dll"]
