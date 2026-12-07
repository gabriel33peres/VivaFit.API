# Referência rápida de endpoints

Base local: `https://localhost:7004`

Exceto os endpoints de autenticação, todas as rotas requerem cabeçalho `Authorization: Bearer {token}`.

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/Auth/registrar` | Registra usuário |
| POST | `/api/Auth/login` | Autentica e retorna JWT |
| GET | `/api/Alunos` | Lista alunos |
| GET | `/api/Alunos/{id}` | Consulta aluno |
| POST | `/api/Alunos` | Cria aluno |
| PUT | `/api/Alunos/{id}` | Atualiza aluno |
| DELETE | `/api/Alunos/{id}` | Exclui aluno sem vínculos |
| GET/POST | `/api/Professores` | Lista/cria professores |
| GET/PUT/DELETE | `/api/Professores/{id}` | Consulta/altera/exclui professor |
| GET/POST | `/api/Planos` | Lista/cria planos |
| GET/PUT/DELETE | `/api/Planos/{id}` | Consulta/altera/exclui plano |
| GET/POST | `/api/Matriculas` | Lista/cria matrículas |
| GET/DELETE | `/api/Matriculas/{id}` | Consulta/exclui matrícula sem pagamentos |
| PUT | `/api/Matriculas/{id}/cancelar` | Cancela matrícula |
| GET/POST | `/api/Treinos` | Lista/cria treinos |
| GET/PUT/DELETE | `/api/Treinos/{id}` | Consulta/altera/exclui treino |
| GET/POST | `/api/Pagamentos` | Lista/cria pagamentos |
| GET/DELETE | `/api/Pagamentos/{id}` | Consulta/exclui pagamento |
| PUT | `/api/Pagamentos/{id}/pagar` | Registra quitação |
| GET/POST | `/api/Avaliacoes` | Lista/cria avaliações |
| GET/PUT/DELETE | `/api/Avaliacoes/{id}` | Consulta/altera/exclui avaliação |
| GET/POST | `/api/Frequencias` | Lista/cria frequências |
| GET/DELETE | `/api/Frequencias/{id}` | Consulta/exclui frequência |
| PUT | `/api/Frequencias/{id}/saida` | Registra saída |

## Exemplos de corpo

### Registrar usuário

```json
{
  "nome": "Administrador VivaFit",
  "email": "admin@vivafit.local",
  "senha": "VivaFit@2026"
}
```

### Criar aluno

```json
{
  "nome": "João Pedro Santos",
  "cpf": "98765432100",
  "email": "joao.pedro@vivafit.com",
  "telefone": "13988887777",
  "dataNascimento": "2000-05-15T00:00:00"
}
```

### Criar plano

```json
{
  "nome": "Plano Mensal",
  "descricao": "Acesso mensal à academia",
  "valor": 119.90,
  "duracaoDias": 30,
  "ativo": true
}
```

### Criar matrícula

```json
{
  "alunoId": 1,
  "planoId": 1,
  "dataInicio": "2026-12-04T00:00:00"
}
```

### Criar treino

```json
{
  "nome": "Treino de Hipertrofia A",
  "descricao": "Treino de membros superiores",
  "alunoId": 1,
  "professorId": 1
}
```
