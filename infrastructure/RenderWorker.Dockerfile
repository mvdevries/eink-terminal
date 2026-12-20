FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:11.0 AS backend
ARG TARGETARCH
ARG VERSION=0.0.0
WORKDIR /src
COPY backend/global.json backend/Directory.Build.props backend/Directory.Packages.props backend/EinkTerminal.slnx ./
COPY backend/src/ src/
RUN dotnet publish src/EinkTerminal.RenderWorker/EinkTerminal.RenderWorker.csproj -c Release -a "$TARGETARCH" --self-contained false -o /app/publish /p:UseAppHost=false /p:Version="$VERSION"

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
ENV PLAYWRIGHT_BROWSERS_PATH=/ms-playwright \
    ASPNETCORE_URLS=http://+:8080
COPY --from=backend /app/publish ./
RUN apt-get update \
    && apt-get install -y --no-install-recommends libatomic1 \
    && PLAYWRIGHT_NODE="$(find .playwright/node -type f -name node | head -n 1)" \
    && test -n "$PLAYWRIGHT_NODE" \
    && "$PLAYWRIGHT_NODE" .playwright/package/cli.js install --with-deps chromium-headless-shell \
    && chmod -R a+rX /ms-playwright /app/.playwright \
    && rm -rf /var/lib/apt/lists/*
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "EinkTerminal.RenderWorker.dll"]
