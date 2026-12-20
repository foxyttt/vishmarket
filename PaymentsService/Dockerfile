FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["PaymentsService/PaymentsService.Models/PaymentsService.Models.csproj", "PaymentsService/PaymentsService.Models/"]
COPY ["PaymentsService/PaymentsService.Infrastructure/PaymentsService.Infrastructure.csproj", "PaymentsService/PaymentsService.Infrastructure/"]
COPY ["PaymentsService/PaymentsService.UseCases/PaymentsService.UseCases.csproj", "PaymentsService/PaymentsService.UseCases/"]
COPY ["PaymentsService/PaymentsService.Presentation/PaymentsService.Presentation.csproj", "PaymentsService/PaymentsService.Presentation/"]
COPY ["PaymentsService/PaymentsService.Host/PaymentsService.Host.csproj", "PaymentsService/PaymentsService.Host/"]

RUN dotnet restore "PaymentsService/PaymentsService.Host/PaymentsService.Host.csproj"

COPY . .

WORKDIR "/src/PaymentsService/PaymentsService.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "PaymentsService.Host.dll"]
