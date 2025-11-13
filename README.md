# DIO - Trilha .NET - API e Entity Framework
www.dio.me

## Desafio de projeto
Para este desafio, você precisará usar seus conhecimentos adquiridos no módulo de API e Entity Framework, da trilha .NET da DIO.

## Contexto
Você precisa construir um sistema gerenciador de tarefas, onde você poderá cadastrar uma lista de tarefas que permitirá organizar melhor a sua rotina.

Essa lista de tarefas precisa ter um CRUD, ou seja, deverá permitir a você obter os registros, criar, salvar e deletar esses registros.

A sua aplicação deverá ser do tipo Web API ou MVC, fique a vontade para implementar a solução que achar mais adequado.

A sua classe principal, a classe de tarefa, deve ser a seguinte:

![Diagrama da classe Tarefa](diagrama.png)

Não se esqueça de gerar a sua migration para atualização no banco de dados.

## Como executar o projeto

### Pré-requisitos
- .NET 6.0 SDK
- SQL Server ou SQL Server LocalDB
- Visual Studio 2022 ou Visual Studio Code

### Passos para executar
1. Clone este repositório
2. Navegue até a pasta do projeto
3. Configure a string de conexão no arquivo `appsettings.Development.json`
4. Execute as migrations para criar o banco de dados:
   ```bash
   dotnet ef migrations add PrimeiraMigration
   dotnet ef database update
   ```
5. Execute o projeto:
   ```bash
   dotnet run
   ```
6. Acesse a documentação da API em: `https://localhost:7xxx/swagger`

### Tecnologias utilizadas
- ASP.NET Core 6.0
- Entity Framework Core 6.0
- SQL Server
- Swagger/OpenAPI para documentação

### Padrões de arquitetura implementados
- Repository Pattern através do Entity Framework
- Dependency Injection
- RESTful API principles
- Data Transfer Objects (DTOs)
- Model-View-Controller (MVC)

## Métodos esperados
É esperado que você crie o seus métodos conforme a seguir:


**Swagger**


![Métodos Swagger](swagger.png)


**Endpoints**


| Verbo  | Endpoint                | Parâmetro | Body          |
|--------|-------------------------|-----------|---------------|
| GET    | /Tarefa/{id}            | id        | N/A           |
| PUT    | /Tarefa/{id}            | id        | Schema Tarefa |
| DELETE | /Tarefa/{id}            | id        | N/A           |
| GET    | /Tarefa/ObterTodos      | N/A       | N/A           |
| GET    | /Tarefa/ObterPorTitulo  | titulo    | N/A           |
| GET    | /Tarefa/ObterPorData    | data      | N/A           |
| GET    | /Tarefa/ObterPorStatus  | status    | N/A           |
| POST   | /Tarefa                 | N/A       | Schema Tarefa |

Esse é o schema (model) de Tarefa, utilizado para passar para os métodos que exigirem

```json
{
  "id": 0,
  "titulo": "string",
  "descricao": "string",
  "data": "2022-06-08T01:31:07.056Z",
  "status": "Pendente"
}
```

### Exemplos de uso

#### Criar uma tarefa
```bash
curl -X POST "https://localhost:7xxx/Tarefa" \
  -H "Content-Type: application/json" \
  -d '{
    "titulo": "Estudar .NET",
    "descricao": "Completar o curso de .NET da DIO",
    "data": "2023-12-31T23:59:59",
    "status": "Pendente"
  }'
```

#### Buscar todas as tarefas
```bash
curl -X GET "https://localhost:7xxx/Tarefa/ObterTodos"
```

#### Buscar tarefa por ID
```bash
curl -X GET "https://localhost:7xxx/Tarefa/1"
```

#### Atualizar uma tarefa
```bash
curl -X PUT "https://localhost:7xxx/Tarefa/1" \
  -H "Content-Type: application/json" \
  -d '{
    "titulo": "Estudar .NET - Atualizado",
    "descricao": "Completar o curso de .NET da DIO - Módulo avançado",
    "data": "2023-12-31T23:59:59",
    "status": "Finalizado"
  }'
```

#### Deletar uma tarefa
```bash
curl -X DELETE "https://localhost:7xxx/Tarefa/1"
```

### Funcionalidades implementadas
- CRUD completo de tarefas
- Validação de dados de entrada
- Tratamento de erros com retorno adequado
- Busca por título (parcial)
- Busca por data
- Busca por status
- Documentação automática via Swagger

### Estrutura do projeto
```
TrilhaApiDesafio/
├── Controllers/          # Controladores da API
│   └── TarefaController.cs
├── Models/              # Modelos de dados
│   ├── Tarefa.cs
│   └── EnumStatusTarefa.cs
├── Context/             # Contexto do Entity Framework
│   └── OrganizadorContext.cs
├── appsettings.json     # Configurações da aplicação
└── Program.cs          # Ponto de entrada da aplicação
```

## Solução
O código implementa um sistema completo de gerenciamento de tarefas com todas as funcionalidades especificadas. Todos os endpoints estão funcionais e incluem validações apropriadas para garantir a integridade dos dados.