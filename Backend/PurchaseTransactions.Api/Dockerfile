# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy csproj and restore
COPY ["PurchaseTransactions.Api.csproj", "."]
RUN dotnet restore "PurchaseTransactions.Api.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "PurchaseTransactions.Api.csproj" -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish "PurchaseTransactions.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "PurchaseTransactions.Api.dll"]
