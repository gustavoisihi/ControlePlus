# Etapa de build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore "ControlePlus.csproj"

RUN dotnet publish "ControlePlus.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore


# Etapa de execução
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "ControlePlus.dll"]