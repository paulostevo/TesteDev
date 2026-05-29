# Inventário Comercial — Desafio de Código 2026

Sistema full stack para gestão de **Categorias** e **Produtos**, desenvolvido com **.NET 9**, **SQL Server**, **EF Core** e **Nuxt 3**.

---

## Pré-requisitos

- [.NET SDK 9](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org/)
- [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb) (ou SQL Server local)

---

## Passo a passo para executar

### 1. Back-end (API)

```bash
cd backend
dotnet restore
dotnet ef database update --project API.Infra --startup-project API
dotnet run --project API --launch-profile http
```

- API: `http://localhost:5044`
- Swagger: `http://localhost:5044/swagger`

### 2. Front-end (Nuxt 3)

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

- Interface: `http://localhost:3000`
- Páginas: `/categorias` e `/produtos`

### 3. Testes automatizados (opcional)

```bash
cd backend
dotnet test API.Tests/API.Tests.csproj
```

---

## Estrutura do projeto

```
TesteDev/
├── backend/
│   ├── API/            → Apresentação (controllers, swagger, erros)
│   ├── API.Business/   → Regras de negócio e services
│   ├── API.Infra/      → EF Core, repositórios e migrations
│   ├── API.Tests/      → Testes unitários (xUnit)
│   └── Inventory.sln
└── frontend/           → Interface Nuxt 3
```

---

## Endpoints principais

| Método | Rota |
|--------|------|
| GET/POST | `/api/categorias` |
| PUT/DELETE | `/api/categorias/{id}` |
| GET/POST | `/api/produtos` |
| PUT/DELETE | `/api/produtos/{id}` |

**Exemplo — criar categoria:**

```json
POST /api/categorias
{
  "name": "Eletronicos",
  "description": "Produtos eletronicos"
}
```

**Exemplo — criar produto:**

```json
POST /api/produtos
{
  "name": "Notebook Pro",
  "description": "Notebook profissional",
  "price": 4599.90,
  "categoryId": 1
}
```

> O campo `name` é obrigatório e deve ter no mínimo **5 caracteres**.

---

## Extras desenvolvidos (além do escopo base)

- **Arquitetura em 3 camadas** — `API` (Presentation), `API.Business` (Business) e `API.Infra` (Infrastructure)
- **Tratamento global de erros** — middleware centralizado com respostas padronizadas (`400`, `404`, `409`, `500`)
- **Swagger** — documentação interativa com summaries XML nos endpoints e DTOs
- **Testes unitários com xUnit** — cobertura de validações e regras de negócio (`API.Tests`)
- **UI moderna em português** — modais, confirmação de exclusão, toast de erros e atualização reativa sem reload

---

## Configuração do banco

Connection string em `backend/API/appsettings.json`:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InventoryDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Ajuste conforme seu ambiente SQL Server, se necessário.
