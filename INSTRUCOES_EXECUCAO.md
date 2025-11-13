# Instruções para Execução do Projeto

## Pré-requisitos
- .NET 6.0 SDK instalado
- SQL Server ou SQL Server LocalDB
- Visual Studio 2022, Visual Studio Code, ou Rider

## Passos para configurar e executar

### 1. Clonar o repositório
```bash
git clone https://github.com/nevesmarcos42/trilha-net-api-desafio.git
cd trilha-net-api-desafio
```

### 2. Configurar a string de conexão
Edite o arquivo `appsettings.Development.json` e configure a string de conexão conforme seu ambiente:

**Para SQL Server LocalDB (padrão):**
```json
"ConexaoPadrao": "Server=(localdb)\\mssqllocaldb;Database=TarefasDB;Trusted_Connection=true;MultipleActiveResultSets=true"
```

**Para SQL Server completo:**
```json
"ConexaoPadrao": "Server=localhost;Database=TarefasDB;Trusted_Connection=true;MultipleActiveResultSets=true"
```

**Para SQL Server com autenticação:**
```json
"ConexaoPadrao": "Server=localhost;Database=TarefasDB;User Id=sa;Password=SuaSenha;MultipleActiveResultSets=true"
```

### 3. Instalar as dependências
```bash
dotnet restore
```

### 4. Gerar e aplicar as migrations
```bash
# Gerar a primeira migration
dotnet ef migrations add PrimeiraMigration

# Aplicar as migrations ao banco de dados
dotnet ef database update
```

### 5. Executar o projeto
```bash
dotnet run
```

### 6. Acessar a documentação
Após executar o projeto, acesse:
- **Swagger UI**: `https://localhost:7xxx` (onde xxx é a porta configurada)
- **API Base URL**: `https://localhost:7xxx/Tarefa`

## Troubleshooting

### Erro: "No DbContext was found"
Se você encontrar este erro ao executar as migrations, certifique-se de:
1. Estar na pasta raiz do projeto
2. Ter o pacote `Microsoft.EntityFrameworkCore.Design` instalado
3. A string de conexão estar configurada corretamente

### Erro: "A network-related or instance-specific error"
Este erro indica problemas de conexão com o SQL Server:
1. Verifique se o SQL Server está rodando
2. Confirme se a string de conexão está correta
3. Para LocalDB, certifique-se de que está instalado

### Porta já em uso
Se a porta padrão já estiver em uso, você pode:
1. Modificar o arquivo `Properties/launchSettings.json`
2. Ou usar `dotnet run --urls="https://localhost:5001;http://localhost:5000"`

## Testes dos Endpoints

### Usando curl

**Criar uma nova tarefa:**
```bash
curl -X POST "https://localhost:7xxx/Tarefa" \
  -H "Content-Type: application/json" \
  -d '{
    "titulo": "Minha primeira tarefa",
    "descricao": "Descrição da tarefa",
    "data": "2024-12-31T23:59:59",
    "status": "Pendente"
  }'
```

**Listar todas as tarefas:**
```bash
curl -X GET "https://localhost:7xxx/Tarefa/ObterTodos"
```

**Buscar tarefa por ID:**
```bash
curl -X GET "https://localhost:7xxx/Tarefa/1"
```

**Buscar tarefas por título:**
```bash
curl -X GET "https://localhost:7xxx/Tarefa/ObterPorTitulo?titulo=primeira"
```

**Buscar tarefas por status:**
```bash
curl -X GET "https://localhost:7xxx/Tarefa/ObterPorStatus?status=Pendente"
```

**Atualizar uma tarefa:**
```bash
curl -X PUT "https://localhost:7xxx/Tarefa/1" \
  -H "Content-Type: application/json" \
  -d '{
    "titulo": "Tarefa atualizada",
    "descricao": "Nova descrição",
    "data": "2024-12-31T23:59:59",
    "status": "Finalizado"
  }'
```

**Deletar uma tarefa:**
```bash
curl -X DELETE "https://localhost:7xxx/Tarefa/1"
```

## Estrutura do Banco de Dados

A migration criará a seguinte tabela:

```sql
CREATE TABLE [Tarefas] (
    [Id] int NOT NULL IDENTITY,
    [Titulo] nvarchar(100) NOT NULL,
    [Descricao] nvarchar(500) NULL,
    [Data] datetime2 NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Tarefas] PRIMARY KEY ([Id])
);
```

## Status Values
- `0` = Pendente
- `1` = Finalizado