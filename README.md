# VivaFit API

API REST para gerenciamento de uma academia, desenvolvida em C# com ASP.NET Core 10, Entity Framework Core 10 e SQL Server.

## Tecnologias

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10 (Code First e Migrations)
- SQL Server
- Autenticação JWT
- OpenAPI
- Data Annotations para validação de entrada

## Organização do projeto

```text
VivaFit.API/
├── Controllers/       # Endpoints HTTP
├── Data/              # DbContext e configuração do EF Core
├── DTOs/              # Objetos de entrada e saída da API
├── Interfaces/        # Contratos dos serviços
├── Migrations/        # Histórico de migrações do banco
├── Models/            # Entidades do domínio
├── Services/          # Regras de negócio e acesso aos dados
├── Properties/        # Configurações de execução local
├── Program.cs         # Configuração, DI, JWT e middlewares
└── appsettings*.json  # Configurações por ambiente
```

## Pré-requisitos

- .NET SDK 10
- SQL Server (Developer, Express ou outra edição compatível)
- Visual Studio 2026 ou Visual Studio Code
- Ferramenta EF Core: `dotnet tool install --global dotnet-ef`

## Configuração

1. Abra `VivaFit.API.csproj` no Visual Studio ou abra a pasta do projeto.
2. Confira a conexão `ConnectionStrings:DefaultConnection` em `appsettings.json`.
3. Para execução local, a chave JWT de desenvolvimento está em `appsettings.Development.json`.
4. Para outros ambientes, configure `Jwt__Key`, `Jwt__Issuer` e `Jwt__Audience` por variáveis de ambiente. Não publique chaves reais no Git.

A conexão padrão usa autenticação integrada do Windows e aponta para `localhost`, banco `VivaFitDB`. Ajuste o servidor conforme sua instalação do SQL Server.

## Criar/atualizar o banco

No terminal, dentro da pasta que contém `VivaFit.API.csproj`:

```bash
dotnet restore
dotnet ef database update
```

As migrations existentes criam as tabelas e os relacionamentos do banco. Para criar uma nova migration após alterar entidades:

```bash
dotnet ef migrations add NomeDaMigracao
dotnet ef database update
```

## Executar

```bash
dotnet run
```

Perfis locais configurados:
- HTTP: `http://localhost:5117`
- HTTPS: `https://localhost:7004`

Em ambiente Development, a especificação OpenAPI fica disponível em:

```text
https://localhost:7004/openapi/v1.json
```

## Autenticação

Os endpoints de registro e login são públicos:

- `POST /api/Auth/registrar`
- `POST /api/Auth/login`

O registro recebe `nome`, `email` e `senha` (mínimo de 8 caracteres). A senha é armazenada como hash PBKDF2 com salt aleatório; a senha original não é persistida.

O login retorna um token JWT. Para acessar os demais endpoints, envie:

```http
Authorization: Bearer SEU_TOKEN
```

## Endpoints

Todos os recursos abaixo exigem JWT, exceto `Auth`.

| Recurso | Rotas principais |
|---|---|
| Alunos | `GET/POST /api/Alunos`, `GET/PUT/DELETE /api/Alunos/{id}` |
| Professores | `GET/POST /api/Professores`, `GET/PUT/DELETE /api/Professores/{id}` |
| Planos | `GET/POST /api/Planos`, `GET/PUT/DELETE /api/Planos/{id}` |
| Matrículas | `GET/POST /api/Matriculas`, `GET/DELETE /api/Matriculas/{id}`, `PUT /api/Matriculas/{id}/cancelar` |
| Treinos | `GET/POST /api/Treinos`, `GET/PUT/DELETE /api/Treinos/{id}` |
| Pagamentos | `GET/POST /api/Pagamentos`, `GET/DELETE /api/Pagamentos/{id}`, `PUT /api/Pagamentos/{id}/pagar` |
| Avaliações | `GET/POST /api/Avaliacoes`, `GET/PUT/DELETE /api/Avaliacoes/{id}` |
| Frequências | `GET/POST /api/Frequencias`, `GET/DELETE /api/Frequencias/{id}`, `PUT /api/Frequencias/{id}/saida` |

Os métodos GET retornam dados projetados para evitar serializar diretamente os relacionamentos das entidades. Alunos e planos utilizam DTOs de resposta explícitos.

## Regras de negócio implementadas

- CPF e e-mail de aluno não podem ser duplicados.
- Não é permitido excluir aluno com matrícula, treino, avaliação ou frequência vinculada; nesses casos, o cadastro deve ser inativado.
- Nome de plano não pode ser duplicado.
- Não é permitido excluir plano com matrículas vinculadas.
- Matrícula exige aluno e plano existentes e ativos.
- Um aluno não pode manter duas matrículas ativas simultaneamente.
- A data final da matrícula é calculada com base na duração do plano.
- Treino exige aluno e professor existentes e ativos.
- Avaliação e frequência exigem aluno ativo.
- Não é permitido registrar novamente a saída de uma frequência.
- Pagamento já quitado não pode ser quitado novamente.

## Códigos HTTP utilizados

- `200 OK`: consulta ou atualização concluída.
- `201 Created`: registro criado.
- `204 No Content`: exclusão ou ação concluída sem corpo de resposta.
- `400 Bad Request`: dados inválidos ou referência inexistente.
- `401 Unauthorized`: token ausente/inválido ou credenciais incorretas.
- `404 Not Found`: registro não encontrado.
- `409 Conflict`: conflito com uma regra de negócio, como duplicidade ou vínculo existente.

## Testes manuais recomendados

1. Registrar usuário e autenticar para obter JWT.
2. Consultar alunos e planos com token (`200`).
3. Criar aluno e plano válidos (`201`).
4. Tentar cadastrar CPF/e-mail ou nome de plano duplicado (`409`).
5. Criar matrícula com aluno e plano ativos (`201`).
6. Tentar criar segunda matrícula ativa para o mesmo aluno (`409`).
7. Criar treino com aluno e professor ativos (`201`).
8. Criar avaliação e frequência para aluno ativo (`201`).
9. Registrar saída da frequência e tentar repetir a operação (`409`).
10. Tentar excluir entidade com dependências (`409`).
11. Consultar identificador inexistente (`404`).
12. Enviar DTO inválido (`400`).

## Observações de segurança

- `appsettings.Development.json` contém somente uma chave de desenvolvimento para execução local. Não reutilize essa chave em produção.
- Configure segredo JWT e credenciais do banco por variáveis de ambiente/gerenciador de segredos em ambientes reais.
- Não versione tokens, senhas, arquivos `.user`, `bin/` ou `obj/`.
- O projeto não retorna `SenhaHash` nos endpoints.

## Limitações desta entrega

Este repositório contém o projeto **VivaFit.API**. O frontend VivaFit.Web não estava incluído no ZIP recebido e, portanto, não foi alterado nesta organização.
