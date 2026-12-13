FROM --platform=$BUILDPLATFORM node:26-slim AS frontend
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:11.0 AS backend
ARG TARGETARCH
WORKDIR /src
COPY VERSION ./
COPY backend/global.json backend/Directory.Build.props backend/Directory.Packages.props backend/EinkTerminal.slnx ./
COPY backend/src/ src/
RUN dotnet publish src/EinkTerminal.Api/EinkTerminal.Api.csproj -c Release -a "$TARGETARCH" --self-contained false -o /app/publish /p:UseAppHost=false /p:Version="$(cat VERSION)"

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=backend /app/publish ./
COPY --from=frontend /src/frontend/dist/eink-terminal/browser ./wwwroot
RUN mkdir -p /data && chown -R app:app /data
VOLUME /data
ENV ASPNETCORE_URLS=http://+:8080 \
    EinkTerminal__DataRoot=/data \
    Apps__Root=/data/apps
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "EinkTerminal.Api.dll"]
