# Imagem da API para o Render.
# Construída a partir da pasta backend/:  docker build -t parcelafacil-api .

# ---------- Etapa 1: compilar (imagem com o SDK completo do .NET) ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia só o .csproj e restaura os pacotes primeiro: enquanto o .csproj não mudar,
# o Docker reaproveita esta camada e não baixa os pacotes de novo.
COPY ParcelaFacil.Api/ParcelaFacil.Api.csproj ParcelaFacil.Api/
RUN dotnet restore ParcelaFacil.Api/ParcelaFacil.Api.csproj

# Copia o resto do código da API e gera a versão final (Release) em /app.
COPY ParcelaFacil.Api/ ParcelaFacil.Api/
RUN dotnet publish ParcelaFacil.Api/ParcelaFacil.Api.csproj -c Release -o /app --no-restore

# ---------- Etapa 2: rodar (imagem menor, só com o runtime do ASP.NET) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# DATABASE_URL e FRONTEND_URL NÃO ficam na imagem: vêm das variáveis de ambiente
# configuradas no painel do Render.
#
# O Render informa a porta na variável PORT. Se ela não existir (ex.: rodando local), usa 8080.
EXPOSE 8080
CMD ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-8080} dotnet ParcelaFacil.Api.dll"]
