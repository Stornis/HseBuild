FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["FileStoringService.Entities/FileStoringService.Entities.csproj", "FileStoringService.Entities/"]
COPY ["FileStoringService.UseCases/FileStoringService.UseCases.csproj", "FileStoringService.UseCases/"]
COPY ["FileStoringService.Infrastructure/FileStoringService.Infrastructure.csproj", "FileStoringService.Infrastructure/"]
COPY ["FileStoringService.Presentation/FileStoringService.Presentation.csproj", "FileStoringService.Presentation/"]
COPY ["FileStoringService.Host/FileStoringService.Host.csproj", "FileStoringService.Host/"]
RUN dotnet restore "FileStoringService.Host/FileStoringService.Host.csproj"
COPY . .
WORKDIR "/src/FileStoringService.Host"
RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileStoringService.Host.dll"]
