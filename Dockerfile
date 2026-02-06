FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY payments-api/payments-api.csproj payments-api/
COPY contracts/Contracts.csproj contracts/

RUN dotnet restore payments-api/payments-api.csproj

COPY payments-api/ payments-api/
COPY contracts/ contracts/

WORKDIR /src/payments-api
RUN dotnet build payments-api.csproj -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src/payments-api
RUN dotnet publish payments-api.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "payments-api.dll"]