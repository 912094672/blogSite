FROM node:18 AS react
WORKDIR /src
COPY src/BlogSite.UI/BlogUI .
RUN npm i
RUN npm run build-dev

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS buildenv
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

FROM buildenv AS build
WORKDIR /src
COPY ["src/BlogSite.UI/BlogSite.UI.csproj", "src/BlogSite.UI/"]
COPY ["src/BlogSite.Api/BlogSite.Api.csproj", "src/BlogSite.Api/"]
COPY ["src/BlogSite.Core/BlogSite.Core.csproj", "src/BlogSite.Core/"]
COPY ["src/BlogSite.SourceGeneratorModule/BlogSite.SourceGeneratorModule.csproj", "src/BlogSite.SourceGeneratorModule/"]
COPY ["src/BlogSite.WxApi/BlogSite.WxApi.csproj", "src/BlogSite.WxApi/"]
RUN dotnet restore "src/BlogSite.UI/BlogSite.UI.csproj"
COPY . .
COPY --from=react ["wwwroot/bundle.js","src/BlogSite.UI/wwwroot/"]
WORKDIR "/src/src/BlogSite.UI"
RUN dotnet ef dbcontext optimize -c ApplicationDbContext -o ./EfOptimize
RUN dotnet build "BlogSite.UI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BlogSite.UI.csproj" -c Release -r linux-x64 -o /app/publish /p:UseAppHost=true /p:PublishReadyToRun=true
COPY ["src/BlogSite.UI/cert.pfx", "app/publish"]

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Docker
ENTRYPOINT ["dotnet", "BlogSite.UI.dll"]