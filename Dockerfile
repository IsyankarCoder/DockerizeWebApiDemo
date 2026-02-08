FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

USER app

HEALTHCHECK --interval=30s --timeout=30s --start-period=5s --retries=3 \
  CMD curl -fsS http://localhost:8080/health || exit 1

# BUILD STAGE
# - Uses SDK  image to restore + build
# ------------------------------------------------

FROM  mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy only csproj first to maximize Docker layer caching for restore
COPY ["DockerizeWebApiDemo.csproj","./"] 

RUN dotnet restore "./DockerizeWebApiDemo.csproj"

# Copy everything else and build
COPY . . 
RUN dotnet build "./DockerizeWebApiDemo.csproj" -c Release -o /app/build

# ------------------------------------------------------------
# PUBLISH STAGE
# - Produces the published output (trimmed for deployment)
# ------------------------------------------------------------

FROM build AS publish
RUN dotnet publish "./DockerizeWebApiDemo.csproj" -c Release -o /app/publish /p:UseAppHost=false

#------------------------------------------------------------
# FINAL STAGE
# -Copy published output into runtime image
#------------------------------------------------------------

FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .
ENTRYPOINT [ "dotnet","DockerizeWebApiDemo.dll" ]



