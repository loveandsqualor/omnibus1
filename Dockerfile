#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["bussinessamnibus.sln", "."]
COPY ["Bussinessamnibus.WebApp/Bussinessamnibus.WebApp/Bussinessamnibus.WebApp.csproj", "Bussinessamnibus.WebApp/Bussinessamnibus.WebApp/"]
COPY ["Bussinessamnibus.WebApp/Bussinessamnibus.WebApp.Client/Bussinessamnibus.WebApp.Client.csproj", "Bussinessamnibus.WebApp/Bussinessamnibus.WebApp.Client/"]
RUN dotnet restore "bussinessamnibus.sln"
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"
COPY . .
WORKDIR "/src/Bussinessamnibus.WebApp/Bussinessamnibus.WebApp"
RUN dotnet build "Bussinessamnibus.WebApp.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "/src/Bussinessamnibus.WebApp/Bussinessamnibus.WebApp/Bussinessamnibus.WebApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM build AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Bussinessamnibus.WebApp.dll"]
