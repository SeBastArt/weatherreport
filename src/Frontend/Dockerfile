FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
ARG TARGETARCH
ARG BUILDPLATFORM

# Install Node.js for Tailwind CSS
RUN apk add --no-cache nodejs npm

WORKDIR /src
COPY ["Frontend/", "Frontend/"]

# Install npm dependencies and build Tailwind CSS
WORKDIR /src/Frontend
RUN npm install
RUN npx tailwindcss -i ./Styles/input.css -o ./wwwroot/css/tailwind.css --minify

# Build .NET application
WORKDIR /src
RUN dotnet restore "Frontend/Frontend.csproj"
RUN dotnet build "Frontend/Frontend.csproj" -c Release -o /app/build -a $TARGETARCH

FROM build AS publish
RUN dotnet publish "Frontend/Frontend.csproj" -c Release -o /app/publish /p:UseAppHost=false -a $TARGETARCH

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Frontend.dll"]
