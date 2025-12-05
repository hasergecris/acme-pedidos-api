FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Acme.PedidosApi.csproj", "./"]
RUN dotnet restore "Acme.PedidosApi.csproj"


COPY . .

RUN dotnet publish "Acme.PedidosApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Acme.PedidosApi.dll"]
