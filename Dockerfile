# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY nuget.config TaskTracker.sln ./
COPY src/TaskTracker.Api/TaskTracker.Api.csproj src/TaskTracker.Api/
COPY tests/TaskTracker.Api.Tests/TaskTracker.Api.Tests.csproj tests/TaskTracker.Api.Tests/
RUN dotnet restore
COPY . .
RUN dotnet publish src/TaskTracker.Api -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ConnectionStrings__Default="Data Source=/data/tasktracker.db"
RUN mkdir /data && chown $APP_UID /data
USER $APP_UID
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "TaskTracker.Api.dll"]
