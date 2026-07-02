FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["src/learningDocs.Web/learningDocs.csproj", "src/learningDocs.Web/"]
RUN dotnet restore "src/learningDocs.Web/learningDocs.csproj"
COPY src/ src/
RUN dotnet build "src/learningDocs.Web/learningDocs.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/learningDocs.Web/learningDocs.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "learningDocs.dll"]
