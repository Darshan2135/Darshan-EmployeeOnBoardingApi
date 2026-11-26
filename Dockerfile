FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY EmployeeManagementSequel.csproj ./
RUN dotnet restore EmployeeManagementSequel.csproj

COPY . ./
RUN dotnet publish EmployeeManagementSequel.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

RUN mkdir -p /app/logs && chown "$APP_UID:$APP_UID" /app/logs
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish ./
USER $APP_UID

ENTRYPOINT ["dotnet", "EmployeeManagementSequel.dll"]
