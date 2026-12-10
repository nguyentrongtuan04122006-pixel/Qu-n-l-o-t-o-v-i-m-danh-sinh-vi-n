
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["QLDD_API/QLDD_API.csproj", "QLDD_API/"]
COPY ["BLL/BLL.csproj", "BLL/"]
COPY ["DAL/DAL.csproj", "DAL/"]
COPY ["Model/Model.csproj", "Model/"]

RUN dotnet restore "QLDD_API/QLDD_API.csproj"

COPY . .
WORKDIR "/src/QLDD_API"
RUN dotnet publish "QLDD_API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "QLDD_API.dll"]
