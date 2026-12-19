FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["nuget.config", "nuget.config"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Services.Application/CodeDesignPlus.Net.Microservice.Services.Application.csproj", "domain/CodeDesignPlus.Net.Microservice.Services.Application/"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Services.Domain/CodeDesignPlus.Net.Microservice.Services.Domain.csproj", "domain/CodeDesignPlus.Net.Microservice.Services.Domain/"]
COPY ["src/domain/CodeDesignPlus.Net.Microservice.Services.Infrastructure/CodeDesignPlus.Net.Microservice.Services.Infrastructure.csproj", "domain/CodeDesignPlus.Net.Microservice.Services.Infrastructure/"]
COPY ["src/entrypoints/CodeDesignPlus.Net.Microservice.Services.gRpc/CodeDesignPlus.Net.Microservice.Services.gRpc.csproj", "entrypoints/CodeDesignPlus.Net.Microservice.Services.gRpc/"]
RUN dotnet restore "./entrypoints/CodeDesignPlus.Net.Microservice.Services.gRpc/CodeDesignPlus.Net.Microservice.Services.gRpc.csproj" /p:PublishReadyToRun=true
COPY ["src/domain/", "domain/"]
COPY ["src/entrypoints/CodeDesignPlus.Net.Microservice.Services.gRpc/", "entrypoints/CodeDesignPlus.Net.Microservice.Services.gRpc/"]

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN dotnet publish "./entrypoints/CodeDesignPlus.Net.Microservice.Services.gRpc/CodeDesignPlus.Net.Microservice.Services.gRpc.csproj" \
    -c "$BUILD_CONFIGURATION" \
    -o /app/publish \
    /p:UseAppHost=false \
    /p:PublishReadyToRun=true

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
EXPOSE 8080
# GC: valores por defecto de .NET salvo DATAS apagado (Kappali pendings/783). Las variables DOTNET_GC* se leen en
# hexadecimal: un porcentaje se escribe 0x46, nunca 70. Sin DATAS la memoria se queda estable bajo carga.
ENV DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_GCDynamicAdaptationMode=0
USER app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CodeDesignPlus.Net.Microservice.Services.gRpc.dll"]
