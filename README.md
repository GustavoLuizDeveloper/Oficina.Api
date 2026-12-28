# Oficina.Api

API REST para gestão de uma oficina mecânica: cadastro de clientes, veículos, peças e ordens de serviço.

Projeto de portfólio, em desenvolvimento.

## Tecnologias

- C# e ASP.NET Core [versão, ex.: 8]
- Entity Framework Core
- PostgreSQL
- Swagger para documentação e testes da API
- Padrão Repository com injeção de dependência

## Estrutura do projeto

```
Oficina.Api
├── Controllers     # Endpoints da API
├── Data            # AppDbContext (ligação com o banco)
├── Migrations      # Histórico de alterações do banco
├── Models          # Entidades que viram tabelas
└── Repositories    # Acesso aos dados
    └── Interfaces  # Contratos dos repositories
```

## Como rodar

### Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) [versão]
- [PostgreSQL](https://www.postgresql.org/download/)

### Passo a passo

1. Clone o repositório:

```bash
git clone https://github.com/GustavoLuizDeveloper/Oficina.Api.git
cd Oficina.Api
```

2. Crie um banco chamado `oficina` no PostgreSQL:

```sql
CREATE DATABASE oficina;
```

3. Configure a connection string com User Secrets (a senha não fica no código):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=oficina;Username=postgres;Password=SUA_SENHA"
```

4. Crie as tabelas:

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update
```

5. Rode a API:

```bash
dotnet run
```

6. Acesse o Swagger em `https://localhost:[porta]/swagger`.

## Endpoints

### Clientes

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/clients` | Lista os clientes |
| GET | `/api/clients/{id}` | Busca um cliente pelo id |
| POST | `/api/clients` | Cadastra um cliente |
| PUT | `/api/clients/{id}` | Atualiza um cliente |
| DELETE | `/api/clients/{id}` | Exclui um cliente |

Exemplo de cadastro:

```json
{
  "name": "João Silva",
  "phone": "35999999999",
  "email": "joao@email.com"
}
```

## Próximos passos

- [ ] Validações e paginação de clientes
- [ ] Cadastro de veículos vinculados ao cliente
- [ ] Cadastro de peças com controle de estoque
- [ ] Ordens de serviço com baixa de estoque
- [ ] DTOs e camada de Service
- [ ] Testes com xUnit
- [ ] Docker e docker-compose
- [ ] Pipeline com GitHub Actions
- [ ] Front-end em Angular

## Autor

**Gustavo Luiz Silva de Souza**
Desenvolvedor Full-Stack (.NET, Angular, SQL)

[LinkedIn](link-do-seu-linkedin) · [GitHub](https://github.com/GustavoLuizDeveloper)