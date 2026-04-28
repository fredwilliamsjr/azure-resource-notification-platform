FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/Arn.Api/Arn.Api.csproj src/Arn.Api/
RUN dotnet restore src/Arn.Api/Arn.Api.csproj
COPY . .
RUN dotnet publish src/Arn.Api/Arn.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Arn.Api.dll"]
