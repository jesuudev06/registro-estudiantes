FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["StudentRegistration.API/StudentRegistration.API.csproj", "StudentRegistration.API/"]
COPY ["StudentRegistration.Application/StudentRegistration.Application.csproj", "StudentRegistration.Application/"]
COPY ["StudentRegistration.Infrastructure/StudentRegistration.Infrastructure.csproj", "StudentRegistration.Infrastructure/"]
COPY ["StudentRegistration.Domain/StudentRegistration.Domain.csproj", "StudentRegistration.Domain/"]
RUN dotnet restore "StudentRegistration.API/StudentRegistration.API.csproj"
COPY . .
WORKDIR "/src/StudentRegistration.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StudentRegistration.API.dll"]
