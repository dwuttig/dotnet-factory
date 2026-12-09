# Build context is the repository root: docker build -f src/App.Server/Dockerfile .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/App.Contracts src/App.Contracts
COPY src/App.Server.Application src/App.Server.Application
COPY src/App.Server src/App.Server
RUN dotnet publish src/App.Server -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
# Plain HTTP/2 (h2c): appsettings.json already restricts Kestrel to HTTP/2.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "App.Server.dll"]
