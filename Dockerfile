# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar archivo de proyecto y restaurar dependencias
COPY lab14-AlarconAnderson/*.csproj lab14-AlarconAnderson/
RUN dotnet restore lab14-AlarconAnderson/lab14-AlarconAnderson.csproj

# Copiar el resto del código y compilar
COPY lab14-AlarconAnderson/ lab14-AlarconAnderson/
WORKDIR /src/lab14-AlarconAnderson
RUN dotnet build -c Release -o /app/build

# Etapa 2: Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Render usa el puerto 10000 por defecto
ENV ASPNETCORE_URLS=http://+:10000
ENV ASPNETCORE_ENVIRONMENT=Production

# Copiar archivos publicados
COPY --from=publish /app/publish .

# Exponer puerto
EXPOSE 10000

# Punto de entrada
ENTRYPOINT ["dotnet", "lab14-AlarconAnderson.dll"]
