# ---------- FRONTEND BUILD ----------
FROM node:22-alpine AS frontend-build

WORKDIR /frontend

COPY cvparser/package*.json ./
RUN npm install --prefer-offline --no-audit

COPY cvparser/ .
RUN npm run build


# ---------- BACKEND BUILD ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS backend-build

WORKDIR /src

COPY CVParserApplication/CVParserApplication.csproj ./CVParserApplication/
WORKDIR /src/CVParserApplication

RUN dotnet nuget locals all --clear && \
    dotnet restore --disable-parallel || dotnet restore

COPY CVParserApplication/. .
RUN dotnet publish -c Release -o /app/publish


# ---------- FINAL IMAGE ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0

WORKDIR /app

RUN mkdir -p /app/data /app/logs

COPY --from=backend-build /app/publish .
COPY --from=frontend-build /frontend/dist ./wwwroot

EXPOSE 8083
ENV ASPNETCORE_URLS=http://+:8083

ENTRYPOINT ["dotnet", "CVParserApplication.dll"]