FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["OrdersService/OrdersService.Models/OrdersService.Models.csproj", "OrdersService/OrdersService.Models/"]
COPY ["OrdersService/OrdersService.Infrastructure/OrdersService.Infrastructure.csproj", "OrdersService/OrdersService.Infrastructure/"]
COPY ["OrdersService/OrdersService.UseCases/OrdersService.UseCases.csproj", "OrdersService/OrdersService.UseCases/"]
COPY ["OrdersService/OrdersService.Presentation/OrdersService.Presentation.csproj", "OrdersService/OrdersService.Presentation/"]
COPY ["OrdersService/OrdersService.Host/OrdersService.Host.csproj", "OrdersService/OrdersService.Host/"]

RUN dotnet restore "OrdersService/OrdersService.Host/OrdersService.Host.csproj"

COPY . .

WORKDIR "/src/OrdersService/OrdersService.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "OrdersService.Host.dll"]
