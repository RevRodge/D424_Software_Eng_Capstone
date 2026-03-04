# ---------- Build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copies csproj and restore
COPY ./Capstone.Backend/Capstone.api/Capstone.api.csproj ./Capstone.Backend/Capstone.api/
RUN dotnet restore ./Capstone.Backend/Capstone.api/Capstone.api.csproj

# copy everything else and publish
COPY . .
WORKDIR /src/Capstone.Backend/Capstone.api
RUN dotnet publish -c Release -o /app/publish

# ---------- Runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "Capstone.api.dll"]