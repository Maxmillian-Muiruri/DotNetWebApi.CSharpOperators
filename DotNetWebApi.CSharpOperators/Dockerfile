# Build stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["DotNetWebApi.CSharpOperators.csproj", "."]
RUN dotnet restore "DotNetWebApi.CSharpOperators.csproj"

COPY . .
RUN dotnet build "DotNetWebApi.CSharpOperators.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "DotNetWebApi.CSharpOperators.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 80
EXPOSE 443
ENTRYPOINT ["dotnet", "DotNetWebApi.CSharpOperators.dll"]
