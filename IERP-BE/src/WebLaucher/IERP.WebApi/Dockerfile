#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["WebLaucher/IERP.WebApi/IERP.WebApi.csproj", "WebLaucher/IERP.WebApi/"]
COPY ["Builder/IERP.Application.Infrastructure/IERP.Application.Infrastructure.csproj", "Builder/IERP.Application.Infrastructure/"]
COPY ["Builder/IERP.Application.Interfaces/IERP.Application.Interfaces.csproj", "Builder/IERP.Application.Interfaces/"]
COPY ["CommonLibrary/IERP.Common.DbContexts/IERP.Common.DbContexts.csproj", "CommonLibrary/IERP.Common.DbContexts/"]
COPY ["CommonLibrary/IERP.Common.EFCore/IERP.Common.EFCore.csproj", "CommonLibrary/IERP.Common.EFCore/"]
COPY ["CommonLibrary/IERP.Common.EntityInterface/IERP.Common.EntityInterface.csproj", "CommonLibrary/IERP.Common.EntityInterface/"]
COPY ["CommonLibrary/IERP.Common/IERP.Common.csproj", "CommonLibrary/IERP.Common/"]
COPY ["CommonLibrary/IERP.Common.Models/IERP.Common.Models.csproj", "CommonLibrary/IERP.Common.Models/"]
COPY ["Builder/IERP.Application.Dtos/IERP.Application.Dtos.csproj", "Builder/IERP.Application.Dtos/"]
COPY ["Builder/IERP.Application.Services/IERP.Application.Services.csproj", "Builder/IERP.Application.Services/"]
COPY ["CommonLibrary/IERP.Common.Libraries/IERP.Common.Libraries.csproj", "CommonLibrary/IERP.Common.Libraries/"]
RUN dotnet restore "WebLaucher/IERP.WebApi/IERP.WebApi.csproj"
COPY . .
WORKDIR "/src/WebLaucher/IERP.WebApi"
RUN dotnet build "IERP.WebApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "IERP.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
ENV TZ=Asia/Ho_Chi_Minh
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IERP.WebApi.dll"]