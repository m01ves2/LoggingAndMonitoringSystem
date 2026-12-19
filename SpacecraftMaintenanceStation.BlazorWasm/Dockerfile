FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish SpacecraftMaintenanceStation.BlazorWasm/SpacecraftMaintenanceStation.BlazorWasm.csproj -c Release -o /app/publish

FROM nginx:alpine
COPY --from=build /app/publish/wwwroot/ /usr/share/nginx/html/
COPY SpacecraftMaintenanceStation.BlazorWasm/nginx.conf /etc/nginx/conf.d/default.conf