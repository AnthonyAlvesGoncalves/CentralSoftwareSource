# CentralSoftwareSource API - Documentacao de uso

## Visao geral

Esta API gerencia softwares e suas versoes. A aplicacao esta organizada em camadas:

- `CentralSoftware.API`: controllers e configuracao da API.
- `CentralSoftware.Application`: servicos, contratos e DTOs.
- `CentralSoftware.Infraestrutura`: `DbContext` e repositorio com Entity Framework Core.
- `CentralSoftware.Domain`: entidades, regras de dominio e enum de status.
- `CentralSoftware.API.Test`: testes automatizados com xUnit e Moq.

O projeto usa:

- .NET `net10.0`
- ASP.NET Core Web API
- Entity Framework Core `10.0.9`
- SQL Server LocalDB pela connection string atual
- xUnit para testes

## Caminho do projeto

```powershell
F:\Projetos\CentralSoftwareSource
```

Projeto principal da API:

```powershell
F:\Projetos\CentralSoftwareSource\CentralSoftware.API\CentralSoftware.API.csproj
```

## URLs locais

Conforme `launchSettings.json`, as URLs locais sao:

```text
HTTP : http://localhost:5010
HTTPS: https://localhost:7071
```

Nos exemplos abaixo sera usada a variavel:

```text
{{baseUrl}} = http://localhost:5010
```

## Como executar a API

No PowerShell:

```powershell
dotnet run --project "F:\Projetos\CentralSoftwareSource\CentralSoftware.API\CentralSoftware.API.csproj" --launch-profile http
```

Depois disso, a API deve responder em:

```text
http://localhost:5010/api/Softwares
```

Observacao: o projeto atualmente registra `AddEndpointsApiExplorer`, mas nao registra Swagger/OpenAPI completo. Portanto, por enquanto, o teste manual mais direto e via Postman.

## Banco de dados

### Connection string atual

Arquivo:

```powershell
F:\Projetos\CentralSoftwareSource\CentralSoftware.API\appsettings.json
```

Connection string atual:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CentralSoftwareDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

Essa configuracao cria/usa um banco chamado:

```text
CentralSoftwareDb
```

Servidor:

```text
(localdb)\mssqllocaldb
```

### Tabelas esperadas

Pelo mapeamento atual do `SoftwareDbContext`, o banco deve conter:

#### `dbo.Softwares`

Campos principais:

- `Id`: identificador do software.
- `Nome`: nome do software, obrigatorio.
- `StatusAtual`: status atual do software.
- `DataCriacao`: data de criacao.
- `UltimaAtualizacao`: data da ultima atualizacao.
- `DataDesativacao`: data de desativacao, quando aplicavel.

#### `dbo.VersoesSoftware`

Campos principais:

- `Id`: identificador da versao.
- `SoftwareId`: chave estrangeira para `Softwares`.
- `Versao`: numero/nome da versao.
- `DataLancamento`: data de lancamento.
- `Situacao`: status da versao.
- `DataDepreciacao`: data de depreciacao, quando aplicavel.

### Status

O enum `Status` possui os seguintes valores:

```text
Ativo      = 1
Depreciado = 0
```

Nas respostas JSON, o status aparece como numero.

## Criando o banco com Migrations

O projeto ainda nao possui migrations no codigo atual. Para criar o banco usando EF Core Migrations, siga os passos abaixo.

### 1. Instalar ou verificar o `dotnet-ef`

```powershell
dotnet tool install --global dotnet-ef
```

Se ele ja estiver instalado, use:

```powershell
dotnet tool update --global dotnet-ef
```

Verifique:

```powershell
dotnet ef --version
```

### 2. Adicionar o pacote de design do EF Core

O projeto da API possui `Microsoft.EntityFrameworkCore` e `Microsoft.EntityFrameworkCore.SqlServer`, mas para migrations normalmente tambem e necessario o pacote `Microsoft.EntityFrameworkCore.Design`.

```powershell
dotnet add "F:\Projetos\CentralSoftwareSource\CentralSoftware.API\CentralSoftware.API.csproj" package Microsoft.EntityFrameworkCore.Design --version 10.0.9
```

### 3. Criar a migration inicial

Como o `DbContext` esta em `CentralSoftware.Infraestrutura` e a inicializacao esta em `CentralSoftware.API`, use `--project` e `--startup-project`:

```powershell
dotnet ef migrations add InitialCreate `
  --project "F:\Projetos\CentralSoftwareSource\CentralSoftware.Infraestrutura\CentralSoftware.Infraestrutura.csproj" `
  --startup-project "F:\Projetos\CentralSoftwareSource\CentralSoftware.API\CentralSoftware.API.csproj" `
  --context SoftwareDbContext `
  --output-dir Migrations
```

Isso deve criar uma pasta parecida com:

```text
F:\Projetos\CentralSoftwareSource\CentralSoftware.Infraestrutura\Migrations
```

### 4. Aplicar a migration e criar o banco

```powershell
dotnet ef database update `
  --project "F:\Projetos\CentralSoftwareSource\CentralSoftware.Infraestrutura\CentralSoftware.Infraestrutura.csproj" `
  --startup-project "F:\Projetos\CentralSoftwareSource\CentralSoftware.API\CentralSoftware.API.csproj" `
  --context SoftwareDbContext
```

Ao final, o banco `CentralSoftwareDb` deve existir no SQL Server LocalDB.

### 5. Gerar script SQL opcional

Se quiser gerar um script SQL para aplicar manualmente:

```powershell
dotnet ef migrations script --idempotent `
  --project "F:\Projetos\CentralSoftwareSource\CentralSoftware.Infraestrutura\CentralSoftware.Infraestrutura.csproj" `
  --startup-project "F:\Projetos\CentralSoftwareSource\CentralSoftware.API\CentralSoftware.API.csproj" `
  --context SoftwareDbContext `
  --output "F:\Projetos\CentralSoftwareSource\CentralSoftwareDb.sql"
```

## Endpoints

### 1. Listar softwares

```http
GET /api/Softwares
```

URL:

```text
{{baseUrl}}/api/Softwares
```

Body:

```text
Nao possui body.
```

Resposta esperada `200 OK`:

```json
[
  {
    "id": "4d7cdb9a-99ec-4e68-b01c-3f9d9b03fba2",
    "nome": "Central Software",
    "status": 1,
    "dataCriacao": "2026-06-10T12:00:00Z",
    "ultimaAtualizacao": "2026-06-10T12:00:00Z",
    "versoes": [
      {
        "id": "45ce5c49-a998-45c2-810f-e0622a9d2ad6",
        "versao": "1.0.0",
        "dataLancamento": "2026-06-10T12:00:00Z",
        "situacao": 1
      }
    ]
  }
]
```

Possiveis respostas:

- `200 OK`: lista retornada com sucesso.
- `500 Internal Server Error`: erro inesperado.

### 2. Buscar software por ID

```http
GET /api/Softwares/{id}
```

URL:

```text
{{baseUrl}}/api/Softwares/{{softwareId}}
```

Parametros:

- `id`: `Guid` do software.

Resposta esperada `200 OK`:

```json
{
  "id": "4d7cdb9a-99ec-4e68-b01c-3f9d9b03fba2",
  "nome": "Central Software",
  "status": 1,
  "dataCriacao": "2026-06-10T12:00:00Z",
  "ultimaAtualizacao": "2026-06-10T12:00:00Z",
  "versoes": [
    {
      "id": "45ce5c49-a998-45c2-810f-e0622a9d2ad6",
      "versao": "1.0.0",
      "dataLancamento": "2026-06-10T12:00:00Z",
      "situacao": 1
    }
  ]
}
```

Possiveis respostas:

- `200 OK`: software encontrado.
- `404 Not Found`: software nao encontrado.
- `500 Internal Server Error`: erro inesperado.

### 3. Criar software

```http
POST /api/Softwares
```

URL:

```text
{{baseUrl}}/api/Softwares
```

Headers:

```text
Content-Type: application/json
```

Body esperado:

```json
{
  "nome": "Central Software"
}
```

Validacoes:

- `nome` e obrigatorio.
- `nome` deve ter pelo menos 5 caracteres.

Comportamento de dominio:

- Ao criar um software, ele recebe status `Ativo`.
- A data de criacao e preenchida automaticamente.
- Uma versao inicial `1.0.0` e criada automaticamente.

Resposta esperada `201 Created`:

```json
{
  "id": "4d7cdb9a-99ec-4e68-b01c-3f9d9b03fba2",
  "nome": "Central Software",
  "status": 1,
  "dataCriacao": "2026-06-10T12:00:00Z",
  "ultimaAtualizacao": "2026-06-10T12:00:00Z",
  "versoes": [
    {
      "id": "45ce5c49-a998-45c2-810f-e0622a9d2ad6",
      "versao": "1.0.0",
      "dataLancamento": "2026-06-10T12:00:00Z",
      "situacao": 1
    }
  ]
}
```

Possiveis respostas:

- `201 Created`: criado com sucesso.
- `400 Bad Request`: erro de validacao do DTO, por exemplo `nome` ausente ou menor que 5 caracteres.
- `500 Internal Server Error`: erro inesperado.

### 4. Atualizar software

```http
PUT /api/Softwares/{id}
```

URL:

```text
{{baseUrl}}/api/Softwares/{{softwareId}}
```

Headers:

```text
Content-Type: application/json
```

Body esperado:

```json
{
  "nome": "Central Software Atualizado"
}
```

Validacoes:

- `nome` e obrigatorio.
- `nome` deve ter pelo menos 5 caracteres.
- Softwares depreciados nao podem ser modificados.

Resposta esperada `200 OK`:

```json
{
  "id": "4d7cdb9a-99ec-4e68-b01c-3f9d9b03fba2",
  "nome": "Central Software Atualizado",
  "status": 1,
  "dataCriacao": "2026-06-10T12:00:00Z",
  "ultimaAtualizacao": "2026-06-10T12:30:00Z",
  "versoes": [
    {
      "id": "45ce5c49-a998-45c2-810f-e0622a9d2ad6",
      "versao": "1.0.0",
      "dataLancamento": "2026-06-10T12:00:00Z",
      "situacao": 1
    }
  ]
}
```

Possiveis respostas:

- `200 OK`: atualizado com sucesso.
- `400 Bad Request`: erro de validacao do DTO.
- `404 Not Found`: software nao encontrado.
- `500 Internal Server Error`: erro inesperado ou regra de dominio lancando excecao.

### 5. Adicionar nova versao

```http
POST /api/Softwares/{id}/versoes
```

URL:

```text
{{baseUrl}}/api/Softwares/{{softwareId}}/versoes
```

Headers:

```text
Content-Type: application/json
```

Body esperado:

```json
{
  "novaversao": "1.1.0"
}
```

Validacoes:

- `novaversao` e obrigatorio.
- O valor nao pode ser vazio ou apenas espacos.
- Nao e possivel adicionar versao a software depreciado.

Comportamento de dominio:

- As versoes ativas existentes sao depreciadas.
- A nova versao e criada como ativa.

Resposta esperada `200 OK`:

```json
{
  "id": "7bda7ca5-4ee9-4748-a17b-dcb1b8b203c6",
  "versao": "1.1.0",
  "dataLancamento": "2026-06-10T12:45:00Z",
  "situacao": 1
}
```

Possiveis respostas:

- `200 OK`: versao criada com sucesso.
- `400 Bad Request`: erro de validacao do DTO, por exemplo `novaversao` ausente.
- `404 Not Found`: software nao encontrado.
- `500 Internal Server Error`: erro inesperado ou regra de dominio lancando excecao.

### 6. Desativar software

```http
POST /api/Softwares/{id}/desativar
```

URL:

```text
{{baseUrl}}/api/Softwares/{{softwareId}}/desativar
```

Body:

```text
Nao possui body.
```

Comportamento de dominio:

- O software passa para status `Depreciado`.
- As versoes ativas do software tambem sao depreciadas.
- A data de desativacao e preenchida automaticamente.

Resposta esperada:

```http
204 No Content
```

Possiveis respostas:

- `204 No Content`: software desativado com sucesso.
- `404 Not Found`: software nao encontrado.
- `500 Internal Server Error`: erro inesperado ou tentativa de desativar software ja depreciado.

## Como testar no Postman

### 1. Criar um Environment

No Postman:

1. Abra `Environments`.
2. Crie um environment chamado `CentralSoftware Local`.
3. Adicione as variaveis:

```text
baseUrl    = http://localhost:5010
softwareId = deixe vazio inicialmente
```

Selecione esse environment antes de executar as requisicoes.

### 2. Executar a API

No PowerShell:

```powershell
dotnet run --project "F:\Projetos\CentralSoftwareSource\CentralSoftware.API\CentralSoftware.API.csproj" --launch-profile http
```

### 3. Criar software

No Postman:

```http
POST {{baseUrl}}/api/Softwares
```

Headers:

```text
Content-Type: application/json
```

Body:

```json
{
  "nome": "Central Software"
}
```

Na aba `Tests`, voce pode salvar automaticamente o ID retornado:

```javascript
pm.test("Status 201", function () {
  pm.response.to.have.status(201);
});

const body = pm.response.json();
pm.environment.set("softwareId", body.id);
```

### 4. Buscar todos

```http
GET {{baseUrl}}/api/Softwares
```

Resultado esperado:

```text
200 OK
```

### 5. Buscar por ID

```http
GET {{baseUrl}}/api/Softwares/{{softwareId}}
```

Resultado esperado:

```text
200 OK
```

### 6. Atualizar software

```http
PUT {{baseUrl}}/api/Softwares/{{softwareId}}
```

Body:

```json
{
  "nome": "Central Software Atualizado"
}
```

Resultado esperado:

```text
200 OK
```

### 7. Adicionar nova versao

```http
POST {{baseUrl}}/api/Softwares/{{softwareId}}/versoes
```

Body:

```json
{
  "novaversao": "1.1.0"
}
```

Resultado esperado:

```text
200 OK
```

Depois dessa chamada, a versao anterior `1.0.0` deve ficar depreciada e a nova versao deve ficar ativa.

### 8. Desativar software

```http
POST {{baseUrl}}/api/Softwares/{{softwareId}}/desativar
```

Resultado esperado:

```text
204 No Content
```

### 9. Confirmar desativacao

```http
GET {{baseUrl}}/api/Softwares/{{softwareId}}
```

Resultado esperado:

```text
200 OK
```

No retorno, o campo `status` do software deve estar como:

```json
"status": 0
```

As versoes ativas tambem devem estar com:

```json
"situacao": 0
```

## Testes automatizados

Para rodar os testes existentes:

```powershell
dotnet test "F:\Projetos\CentralSoftwareSource\CentralSoftware.API.Test\CentralSoftware.API.Test.csproj" --no-restore
```

Resultado observado na verificacao atual:

```text
Aprovado: 19
Falha: 0
Ignorado: 0
```

Existem warnings de nullable nos testes, mas eles nao impedem a execucao.

## Observacoes importantes

- O controller captura excecoes genericas e retorna `500`. Isso significa que algumas regras de negocio invalidas podem aparecer como `500 Internal Server Error` em vez de `400 Bad Request`.
- O endpoint de criar software cria automaticamente a versao inicial `1.0.0`.
- O endpoint de adicionar versao desativa as versoes ativas anteriores.
- O endpoint de desativar software desativa apenas versoes ativas.
- Ainda nao ha Swagger configurado; para expor documentacao interativa seria necessario adicionar `Swashbuckle.AspNetCore` e configurar `AddSwaggerGen`, `UseSwagger` e `UseSwaggerUI`.
