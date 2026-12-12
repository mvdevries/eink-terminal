FROM mcr.microsoft.com/dotnet/sdk:11.0 AS backend
WORKDIR /src
COPY backend/global.json backend/Directory.Build.props backend/Directory.Packages.props backend/EinkTerminal.slnx ./
COPY backend/src/ src/
RUN dotnet publish src/EinkTerminal.RenderWorker/EinkTerminal.RenderWorker.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
ENV PLAYWRIGHT_BROWSERS_PATH=/ms-playwright \
    ASPNETCORE_URLS=http://+:8080
COPY --from=backend /app/publish ./
RUN .playwright/node/linux-x64/node .playwright/package/cli.js install --with-deps chromium \
    && chmod -R a+rX /ms-playwright \
    && rm -rf /var/lib/apt/lists/*
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "EinkTerminal.RenderWorker.dll"]
