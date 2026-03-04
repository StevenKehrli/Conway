FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
ARG TARGETARCH
RUN case "$TARGETARCH" in \
      amd64) DOTNET_RID=linux-x64 ;; \
      arm64) DOTNET_RID=linux-arm64 ;; \
    esac && \
    dotnet publish Conway -r $DOTNET_RID -c Release --self-contained -o /app/publish && \
    mkdir -p /app/publish/data

FROM mcr.microsoft.com/dotnet/runtime-deps:10.0-noble-chiseled
WORKDIR /app
COPY --chown=app:app --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["./Conway"]
