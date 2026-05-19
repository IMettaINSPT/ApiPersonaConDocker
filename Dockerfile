FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos los archivos .csproj respetando las carpetas reales (ApiPerson vs ApiPersona)
COPY ["ApiPersona/ApiPersona.csproj", "ApiPersona/"]
COPY ["ApiPerson.Domain/ApiPerson.Domain.csproj", "ApiPerson.Domain/"]
COPY ["ApiPerson.Application/ApiPerson.Application.csproj", "ApiPerson.Application/"]
COPY ["ApiPerson.Infrastructure/ApiPerson.Infrastructure.csproj", "ApiPerson.Infrastructure/"]

# Restauramos las dependencias apuntando al proyecto ejecutable
RUN dotnet restore "ApiPersona/ApiPersona.csproj"

# Copiamos todo el resto del código (¡CORREGIDO ACÁ!)
COPY . .

WORKDIR "/src/ApiPersona"

# Compilamos y publicamos
RUN dotnet publish "ApiPersona.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiPersona.dll"]