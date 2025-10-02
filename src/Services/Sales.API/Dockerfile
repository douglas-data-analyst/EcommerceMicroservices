FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Sales.API/Sales.API.csproj", "src/Services/Sales.API/"]
RUN dotnet restore "src/Services/Sales.API/Sales.API.csproj"
COPY . .
WORKDIR "/src/src/Services/Sales.API"
RUN dotnet build "Sales.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Sales.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Install netcat for wait-for-it.sh
RUN apt-get update && apt-get install -y netcat-openbsd

# Copy wait-for-it.sh to /usr/local/bin
COPY src/Services/Sales.API/wait-for-it.sh /usr/local/bin/wait-for-it.sh
RUN chmod +x /usr/local/bin/wait-for-it.sh

# Copy entrypoint.sh to WORKDIR and ensure it's executable
COPY src/Services/Sales.API/entrypoint.sh .
RUN chmod +x entrypoint.sh

ENTRYPOINT ["./entrypoint.sh"]
