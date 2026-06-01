# Football API — Sistema de Gerenciamento de Times e Jogadores

Aplicação full-stack desenvolvida para a disciplina de **Desenvolvimento Web Avançado**. O projeto consiste em uma Web API REST em ASP.NET Core integrada a um frontend em React, permitindo o gerenciamento de times de futebol e seus respectivos jogadores, com autenticação via JWT.

## Integrantes da Equipe

- Alceu Sant'Ana Borges
- Bruno Lorenzi
- Bruno Burkner
- Felipe Bonato Pereira
- Fhael Saporitti Vispo

## Descrição do Sistema

O sistema gerencia **Times** e **Jogadores** de futebol seguindo uma relação de um-para-muitos (um time possui vários jogadores). Através da interface React é possível realizar o CRUD completo de ambas as entidades, consumindo os endpoints da API por requisições HTTP. As operações de escrita (criar, atualizar e deletar) são protegidas e exigem um token JWT válido, obtido na tela de login.

Regras de negócio implementadas no backend:

- Não é possível cadastrar um jogador em um time que não exista.
- Ao atualizar um registro, o ID enviado na URL deve corresponder ao ID do corpo da requisição.
- Ao deletar um time, todos os jogadores vinculados a ele são removidos automaticamente (Cascade Delete).
- O campo `Divisao` do time e o campo `Posicao` do jogador são restritos a valores pré-definidos (enums).

## Tecnologias Utilizadas

### Backend
- **.NET 8 / ASP.NET Core Web API**
- **Entity Framework Core 8** (ORM)
- **SQLite** (banco de dados)
- **Repository Pattern** (separação entre acesso a dados e regra de negócio)
- **JWT Bearer Authentication** (`Microsoft.AspNetCore.Authentication.JwtBearer`)
- **Swagger / Swashbuckle** (documentação e teste dos endpoints)

### Frontend
- **React 18**
- **Vite** (build e dev server)
- **Fetch API** (consumo dos endpoints)

## Estrutura do Projeto

```
FutebolAPI_V5/
├── Controllers/         # AuthController, TimesController, JogadoresController
├── Models/              # Time, Jogador, Login + Enums (Divisao, Posicao)
├── Repository/          # Implementações e Interfaces (Repository Pattern)
├── Data/                # AppDbContext (configuração do EF Core)
├── Migrations/          # Migrations do Entity Framework
├── Program.cs           # Configuração da aplicação (DI, JWT, CORS, Swagger)
└── frontend/frontend/   # Aplicação React + Vite
    └── src/
        ├── App.jsx
        └── components/  # Login.jsx, Times.jsx, Jogadores.jsx
```

## Instruções de Execução

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (versão 18 ou superior)

### 1. Backend (API)

Na pasta raiz do projeto (`FutebolAPI_V5`):

```bash
dotnet restore
dotnet run
```

A API sobe em **http://localhost:5070**. As migrations são aplicadas automaticamente na inicialização e o Swagger fica disponível na raiz (`http://localhost:5070`).

### 2. Frontend (React)

Em outro terminal, na pasta `frontend/frontend`:

```bash
npm install
npm run dev
```

O frontend sobe normalmente em **http://localhost:5173** (porta padrão do Vite). Mantenha a API rodando em paralelo.

### Credenciais de Login

```
Usuário: admin
Senha:   123
```

## Endpoints Principais

### Autenticação (`/api/auth`)
| Método | Rota                  | Descrição                                  | Protegido |
|--------|-----------------------|--------------------------------------------|:---------:|
| POST   | `/api/auth/login`     | Realiza o login e retorna o token JWT      | Não       |
| GET    | `/api/auth/verificar` | Valida o token enviado (endpoint protegido)| Sim       |

### Times (`/api/times`)
| Método | Rota                       | Descrição                                |
|--------|----------------------------|------------------------------------------|
| GET    | `/api/times`               | Lista todos os times                     |
| GET    | `/api/times/{id}`          | Retorna um time pelo ID                  |
| GET    | `/api/times/{id}/jogadores`| Lista os jogadores de um time            |
| POST   | `/api/times`               | Cria um novo time                        |
| PUT    | `/api/times/{id}`          | Atualiza um time existente               |
| DELETE | `/api/times/{id}`          | Deleta um time (e seus jogadores)        |

### Jogadores (`/api/jogadores`)
| Método | Rota                  | Descrição                          |
|--------|-----------------------|------------------------------------|
| GET    | `/api/jogadores`      | Lista todos os jogadores           |
| GET    | `/api/jogadores/{id}` | Retorna um jogador pelo ID         |
| POST   | `/api/jogadores`      | Cria um novo jogador               |
| PUT    | `/api/jogadores/{id}` | Atualiza um jogador existente      |
| DELETE | `/api/jogadores/{id}` | Deleta um jogador                  |

### Exemplo de corpo (POST `/api/times`)
```json
{
  "nome": "Athletico",
  "cidade": "Curitiba",
  "anoFundacao": 1924,
  "divisao": "SerieA"
}
```

### Exemplo de corpo (POST `/api/jogadores`)
```json
{
  "nome": "Fulano",
  "posicao": "Atacante",
  "idade": 25,
  "timeId": 1
}
```

## Autenticação JWT

A autenticação funciona em três etapas:

1. **Login e geração do token** — O cliente envia usuário e senha para `POST /api/auth/login`. Se as credenciais estiverem corretas (`admin` / `123`), o `AuthController` gera um token JWT assinado com uma chave simétrica (HMAC-SHA256) e o retorna no corpo da resposta.

2. **Envio do token** — A partir daí, o frontend guarda o token no estado da aplicação e o envia nas requisições de escrita através do cabeçalho HTTP `Authorization: Bearer <token>`.

3. **Validação no endpoint protegido** — Rotas decoradas com o atributo `[Authorize]` (como `GET /api/auth/verificar`) só são acessíveis com um token válido. O middleware de autenticação configurado no `Program.cs` valida a assinatura do token usando a mesma chave secreta; tokens inválidos ou ausentes resultam em resposta `401 Unauthorized`.

O token possui validade de 1 hora a partir do momento da geração.
