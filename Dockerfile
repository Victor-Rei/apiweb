# Usar a imagem oficial do SDK para buildar a aplicação
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copiar os arquivos do projeto e restaurar dependências
COPY *.csproj ./
RUN dotnet restore

# Copiar todo o código e publicar a aplicação para produção
COPY . ./
RUN dotnet publish -c Release -o out

# Imagem final para rodar a aplicação
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Copiar os arquivos publicados da etapa build
COPY --from=build /app/out .

# Expor a porta que sua aplicação vai rodar
EXPOSE 80

# Comando para rodar a aplicação
ENTRYPOINT ["dotnet", "DBheartzAPI.dll"]

