FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /fonte
COPY . .
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/FreteHub.Api -c Release -o /publicado

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publicado .
RUN mkdir logs && chown $APP_UID logs
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "FreteHub.Api.dll"]
