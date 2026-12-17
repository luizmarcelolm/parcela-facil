# ParcelaFácil

> **Projeto de estudo para portfólio.** Não é um produto nem um serviço comercial: é um exercício completo, do banco ao deploy, para praticar **boas práticas de desenvolvimento full stack**.

Uma aplicação para **parcelar cursos online no Pix ou no boleto** e acompanhar as parcelas num painel. Escolhi esse tema porque ele tem regras de negócio reais e interessantes de implementar: dinheiro, divisão de valores, datas de vencimento, atraso e indicadores.

## O que pratiquei neste projeto

| Tema | Como aparece no projeto |
|---|---|
| **API REST** | ASP.NET Core com controllers, rotas `GET`/`POST`/`PATCH`, códigos HTTP corretos (`201`, `400`, `404`) e DTOs separando o formato da API das tabelas |
| **Arquitetura em camadas** | Controller → Service → Repository → banco, cada camada com uma responsabilidade |
| **Banco de dados e ORM** | PostgreSQL com Entity Framework Core: relacionamentos, índice único, migrations e seed |
| **Regras de negócio** | Geração de parcelas sem perder centavos, limites de parcelas, status "atrasada" calculado e indicadores por período |
| **Testes automatizados** | Testes unitários das regras (xUnit) e um teste ponta a ponta do fluxo principal no navegador (Playwright) |
| **Front-end** | React + TypeScript, componentes reutilizáveis, estados de carregando e erro, tema claro/escuro e gráfico acessível (com visão em tabela) |
| **Segurança básica** | Segredos em variáveis de ambiente (nunca no código) e CORS liberando só o endereço do front |
| **Deploy** | API em contêiner Docker no Render, front no Vercel e banco gerenciado no Neon |
| **Organização** | Monorepo, uma branch por etapa, commits no padrão Conventional Commits e merge na `main` ao fim de cada etapa |

## Por que escolhi esse tema

Muita gente quer fazer um curso mas **não tem cartão de crédito**, ou não tem **limite** no cartão. Uma alternativa que existe no mercado é parcelar no **Pix ou no boleto**. Usei esse cenário como base para o exercício:
- o aluno compra em até **12 parcelas**, sem cartão;
- o sistema gera as parcelas com os vencimentos;
- o painel mostra o que foi pago, o que está pendente e o que está **atrasado**.

## Limites do projeto (de propósito)

Para manter o foco no que eu queria praticar, algumas coisas ficaram de fora:
- **Pagamento simulado:** não há geração de Pix ou boleto, nem integração com banco ou gateway. A parcela é marcada como paga por um botão.
- **Sem login:** não há autenticação nem perfis de usuário. Todas as telas ficam abertas.
- **Dados fictícios:** cursos, alunos e compras vêm de um seed de exemplo.
- **Hospedagem gratuita:** Render, Vercel e Neon nos planos grátis. A API "dorme" sem uso.

## Prints

| Modo claro | Modo escuro |
|---|---|
| ![Dashboard no modo claro](docs/prints/dashboard-claro.png) | ![Dashboard no modo escuro](docs/prints/dashboard-escuro.png) |

## Links

- **Aplicação (Vercel):** https://frontend-parcela-facil.vercel.app
- **API (Render):** https://parcela-facil.onrender.com (ex.: [`/api/health`](https://parcela-facil.onrender.com/api/health) responde `ok` e [`/api/cursos`](https://parcela-facil.onrender.com/api/cursos) lista os cursos)

O plano grátis do Render "dorme" depois de um tempo sem uso: o primeiro acesso pode demorar até cerca de 1 minuto.

## O que a aplicação faz

- **Dashboard:** total vendido, recebido, a receber e atrasado; quantidade de compras e de novos alunos; filtro por dia, semana, mês ou ano; gráfico mensal de recebido × a receber (com a opção "Ver dados em tabela"); botão **Atualizar** e atualização automática ao voltar para a aba do navegador.
- **Cursos:** 6 cursos em cards. Ao clicar, abre o modal de compra com os dados do aluno, Pix ou boleto, número de parcelas e a **simulação** das parcelas com os vencimentos.
- **Compras:** lista de alunos com busca por nome, CPF, e-mail ou telefone. Ao clicar no aluno, aparecem as compras e as parcelas com o status (**Paga**, **Pendente**, **Atrasada**) e o botão **Marcar como paga**.
- **Tema claro/escuro**, com a escolha salva no navegador.

## Stack

| Parte | Tecnologia |
|---|---|
| Back-end | C# com ASP.NET Core Web API (.NET 10) |
| ORM | Entity Framework Core + Npgsql (PostgreSQL) |
| Variáveis de ambiente | DotNetEnv (lê o `.env` no desenvolvimento) |
| Banco | PostgreSQL no Neon |
| Testes do back | xUnit (com o provedor InMemory do EF Core) |
| Front-end | React + TypeScript + Vite |
| Estilo | Tailwind CSS v4 |
| Gráfico | Recharts |
| Testes do front | Playwright (ponta a ponta) |
| Hospedagem | Front no Vercel, API no Render (Docker) |

## Estrutura (monorepo)

```
parcela-facil/
├── backend/
│   ├── ParcelaFacil.Api/
│   │   ├── Controllers/      # recebe a requisição HTTP e devolve a resposta
│   │   ├── Services/         # regras de negócio (ex.: gerar parcelas)
│   │   ├── Repositories/     # acesso ao banco via Entity Framework
│   │   ├── Models/           # entidades = tabelas
│   │   ├── DTOs/             # formatos de entrada e saída da API
│   │   ├── Data/             # AppDbContext e Seed
│   │   ├── Migrations/       # gerado pelo EF Core
│   │   ├── wwwroot/cursos/   # imagens dos cursos
│   │   └── Program.cs        # configuração da aplicação
│   ├── ParcelaFacil.Tests/   # testes xUnit
│   ├── Dockerfile
│   └── .env.example
├── frontend/
│   ├── src/
│   │   ├── components/       # Header, ThemeToggle, CursoCard, modais...
│   │   ├── pages/            # Dashboard, Cursos, Compras
│   │   ├── services/api.ts   # chamadas fetch para a API
│   │   ├── types/            # tipos TypeScript
│   │   └── utils/            # formatação de dinheiro e datas
│   ├── e2e/                  # testes Playwright
│   └── .env.example
├── docs/prints/              # imagens deste README
└── README.md
```

O caminho de uma requisição no back-end é sempre:
**Controller → Service → Repository → AppDbContext → banco**.

## Banco de dados

Quatro tabelas. Valores em **centavos**.

```mermaid
erDiagram
    Cursos ||--o{ Compras : "é comprado em"
    Alunos ||--o{ Compras : "faz"
    Compras ||--|{ Parcelas : "é dividida em"

    Cursos {
        int Id PK
        string Nome
        string Descricao
        string ImagemUrl
        int PrecoCentavos
    }
    Alunos {
        int Id PK
        string Nome
        string Cpf "único, só números"
        string Email
        string Telefone
        datetime CriadoEm "UTC"
    }
    Compras {
        int Id PK
        int AlunoId FK
        int CursoId FK
        int ValorTotalCentavos "preço do curso no momento da compra"
        int NumeroParcelas "1 a 12"
        enum FormaPagamento "Pix ou Boleto"
        datetime DataCompra "UTC"
    }
    Parcelas {
        int Id PK
        int CompraId FK
        int Numero
        int ValorCentavos
        date Vencimento
        enum Status "Pendente ou Paga"
        datetime DataPagamento "UTC, preenchida ao pagar"
    }
```

## Regras de negócio

1. **Gerar parcelas** (ao criar uma compra):
   - valor de cada parcela = `ValorTotalCentavos / NumeroParcelas` (divisão inteira);
   - a sobra da divisão (centavos) vai para a **1ª parcela**, então a soma das parcelas é sempre igual ao total;
   - vencimento da parcela `n` = data da compra + `n` meses;
   - todas começam como `Pendente`.
2. **Número de parcelas** entre 1 e 12. Fora disso, a API responde **400**.
3. **Aluno na compra:** se já existe aluno com o mesmo CPF, ele é reutilizado; senão, um novo é criado.
4. **Pagar parcela:** muda para `Paga` e grava a `DataPagamento`. Pagar uma parcela já paga responde **400**.
5. **Sem cartão de crédito:** só Pix e boleto.
6. **Atrasada** = `Pendente` com vencimento antes de hoje. É calculada, não salva no banco.

### Dashboard

- **Período** por calendário (UTC): `dia` = hoje; `semana` = desde segunda-feira; `mes` = desde o dia 1; `ano` = desde 1º de janeiro.
- **Total vendido**, **compras**, **novos alunos** e **recebido** contam só o que aconteceu no período.
- **A receber** (pendentes no prazo) e **Atrasado** (pendentes vencidas) são o **saldo atual**, qualquer que seja o período.
- **Gráfico:** 12 meses (5 antes, o atual e 6 depois), somando as parcelas pelo mês de vencimento. Pagas entram em "recebido"; pendentes (inclusive atrasadas) em "a receber".

## Rotas da API

| Método | Rota | O que faz |
|---|---|---|
| GET | `/api/health` | Responde `ok` (usado para saber se a API está no ar) |
| GET | `/api/cursos` | Lista os cursos |
| GET | `/api/compras/simulacao?cursoId=1&parcelas=10` | Mostra as parcelas sem salvar |
| POST | `/api/compras` | Cria aluno (se preciso) + compra + parcelas |
| GET | `/api/alunos?busca=ana` | Lista alunos; busca por nome, CPF, e-mail ou telefone |
| GET | `/api/alunos/{id}/compras` | Compras do aluno com as parcelas |
| PATCH | `/api/parcelas/{id}/pagar` | Marca a parcela como paga |
| DELETE | `/api/alunos/{id}` | Apaga o aluno com as compras e parcelas dele. **Só em desenvolvimento**: usada pelo teste ponta a ponta para limpar o banco; em produção responde 404 |
| GET | `/api/dashboard?periodo=mes` | Números do dashboard (`dia`, `semana`, `mes`, `ano`) |

Exemplo de corpo do `POST /api/compras`:

```json
{
  "cursoId": 1,
  "numeroParcelas": 10,
  "formaPagamento": "Pix",
  "aluno": { "nome": "Ana Souza", "cpf": "12345678900", "email": "ana@email.com", "telefone": "12999990000" }
}
```

Erros de regra de negócio voltam como **400** com `{ "mensagem": "..." }`, e registros inexistentes como **404**. O arquivo `backend/ParcelaFacil.Api/ParcelaFacil.Api.http` tem exemplos de todas as rotas.

## Como rodar localmente

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (LTS)
- Um banco PostgreSQL. O projeto usa o [Neon](https://neon.tech) (plano grátis).
- Ferramenta do EF Core: `dotnet tool install --global dotnet-ef`

### 1. Clonar

```bash
git clone https://github.com/luizmarcelolm/parcela-facil.git
cd parcela-facil
```

### 2. API

```bash
cd backend
cp .env.example .env      # no Windows (PowerShell): Copy-Item .env.example .env
```

Edite o `backend/.env` com a sua conexão:

```
DATABASE_URL=Host=SEU_HOST.neon.tech;Database=neondb;Username=SEU_USUARIO;Password=SUA_SENHA;SSL Mode=Require
FRONTEND_URL=http://localhost:5173
```

Crie as tabelas e suba a API:

```bash
dotnet ef database update --project ParcelaFacil.Api
dotnet run --project ParcelaFacil.Api
```

A API sobe em `http://localhost:5000`. Na primeira execução o **seed** preenche o banco com 6 cursos, 8 alunos e 12 compras (só se a tabela de cursos estiver vazia). Teste em `http://localhost:5000/api/health`.

> Se o banco do Neon estiver "dormindo", a primeira conexão pode estourar o tempo e a API parar ao iniciar. Basta rodar `dotnet run` de novo.

### 3. Front

Em outro terminal:

```bash
cd frontend
cp .env.example .env      # VITE_API_URL=http://localhost:5000
npm install
npm run dev
```

Abra `http://localhost:5173`.

## Como rodar os testes

### Back-end (xUnit)

```bash
cd backend
dotnet test
```

Testes das regras de negócio, sem precisar de banco (usam o banco em memória do EF Core):
- a soma das parcelas é igual ao total, e a sobra vai para a 1ª parcela;
- os vencimentos são mês a mês, e 13 parcelas dão erro;
- um CPF existente reutiliza o aluno;
- pagar uma parcela, pagar duas vezes dá erro, e parcela inexistente;
- apagar um aluno apaga junto as compras e parcelas dele;
- o cálculo de "Atrasada";
- os totais do dashboard, o início de cada período e o gráfico de 12 meses.

### Front-end (Playwright, ponta a ponta)

```bash
cd frontend
npx playwright install chromium   # só na primeira vez
npx playwright test
```

O teste abre **Cursos**, compra um curso em **3x no Pix**, vai em **Compras**, busca o aluno, marca a **1ª parcela como paga** e confere o status **Paga**. O Playwright sobe a API e o front sozinho, se ainda não estiverem rodando. Como usa o banco real do `.env`, o teste cria um aluno "Teste Playwright" e, ao terminar (passando ou falhando), **apaga esse aluno** com a compra e as parcelas pela rota `DELETE /api/alunos/{id}`, deixando o banco como estava.

## Deploy

- **API no Render:** Web Service com runtime **Docker**, Root Directory `backend` e Health Check Path `/api/health`. Variáveis: `DATABASE_URL` e `FRONTEND_URL` (endereço do Vercel, sem barra no final).
- **Front no Vercel:** Root Directory `frontend`, preset Vite. Variável: `VITE_API_URL` (endereço do Render, sem barra no final).

O `Dockerfile` compila a API com a imagem do SDK e a executa na imagem menor do ASP.NET, escutando na porta que o Render passa na variável `PORT`.

## Decisões técnicas

- **Dinheiro em centavos (`int`/`long`):** `double` e `float` não representam centavos exatamente (`0.1 + 0.2 = 0.30000000000000004`). Com inteiros, a conta é exata e "a soma das parcelas = total" sempre fecha. Só o front formata para `R$ 1.200,00` na hora de mostrar.
- **"Atrasada" calculada, não salva:** o atraso depende do dia de hoje. Se fosse salvo, alguém teria que atualizar o banco todo dia, e o dado ficaria errado se isso falhasse. Calculando na leitura (`Pendente` + vencimento antes de hoje), o status está sempre certo.
- **Monorepo:** back e front no mesmo repositório. Uma mudança que mexe nos dois (ex.: um campo novo na API e na tela) fica num commit só, e o teste ponta a ponta roda os dois juntos. No deploy, cada serviço aponta para a sua pasta (`backend` no Render, `frontend` no Vercel).
- **Camadas simples:** Controller → Service → Repository, com classes concretas e sem interfaces, para o código ficar fácil de ler. As regras ficam nos services e são testadas com xUnit.
- **Segredos fora do código:** conexão do banco e URLs vêm de variáveis de ambiente (`.env` no desenvolvimento, painel do Render e do Vercel em produção). O `.env` não vai para o Git; o `.env.example` mostra o formato.
- **CORS restrito:** a API só aceita chamadas do navegador vindas do endereço em `FRONTEND_URL`.
- **Imagens dos cursos servidas pela API** (`wwwroot/cursos`), para não depender de sites externos.

## Créditos

Ícones dos cursos: [Lucide](https://lucide.dev) (licença ISC, ver `backend/ParcelaFacil.Api/wwwroot/cursos/LICENCA-LUCIDE.txt`).
