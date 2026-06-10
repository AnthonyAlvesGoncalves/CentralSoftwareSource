## 📌 Endpoints

Documentação dos endpoints responsáveis pelo gerenciamento de softwares e suas versões.

### Base URL

{{baseUrl}}


## 1. Listar softwares

Retorna a lista de softwares cadastrados, incluindo suas respectivas versões.

GET /api/Softwares

URL

{{baseUrl}}/api/Softwares


Body

Este endpoint não possui corpo na requisição.

### Resposta esperada


200 OK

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


### Possíveis respostas

| Status                      | Descrição                    |
| --------------------------- | ---------------------------- |
| `200 OK`                    | Lista retornada com sucesso. |
| `500 Internal Server Error` | Erro inesperado.             |

---

## 2. Buscar software por ID

Retorna os dados de um software específico a partir do seu identificador.


GET /api/Softwares/{id}


### URL


{{baseUrl}}/api/Softwares/{{softwareId}}


### Parâmetros

| Parâmetro | Tipo   | Descrição                        |
| --------- | ------ | -------------------------------- |
| `id`      | `Guid` | Identificador único do software. |

### Resposta esperada


200 OK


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


### Possíveis respostas

| Status                      | Descrição                |
| --------------------------- | ------------------------ |
| `200 OK`                    | Software encontrado.     |
| `404 Not Found`             | Software não encontrado. |
| `500 Internal Server Error` | Erro inesperado.         |

---

## 3. Criar software

Cria um novo software no sistema.


POST /api/Softwares


### URL


{{baseUrl}}/api/Softwares


### Headers


Content-Type: application/json


### Body esperado


{
  "nome": "Central Software"
}


### Validações

| Campo  | Regra                                 |
| ------ | ------------------------------------- |
| `nome` | Obrigatório.                          |
| `nome` | Deve possuir pelo menos 5 caracteres. |

### Comportamento de domínio

Ao criar um software:

* o status inicial será definido como `Ativo`;
* a data de criação será preenchida automaticamente;
* uma versão inicial `1.0.0` será criada automaticamente.

### Resposta esperada


201 Created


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


### Possíveis respostas

| Status                      | Descrição                                                                   |
| --------------------------- | --------------------------------------------------------------------------- |
| `201 Created`               | Software criado com sucesso.                                                |
| `400 Bad Request`           | Erro de validação do DTO, como `nome` ausente ou com menos de 5 caracteres. |
| `500 Internal Server Error` | Erro inesperado.                                                            |

---

## 4. Atualizar software

Atualiza os dados de um software existente.


PUT /api/Softwares/{id}


### URL

{{baseUrl}}/api/Softwares/{{softwareId}}

### Headers


Content-Type: application/json


### Body esperado


{
  "nome": "Central Software Atualizado"
}


### Validações

| Regra                                            |
| ------------------------------------------------ |
| `nome` é obrigatório.                            |
| `nome` deve possuir pelo menos 5 caracteres.     |
| Softwares depreciados não podem ser modificados. |

### Resposta esperada


200 OK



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


### Possíveis respostas

| Status                      | Descrição                                               |
| --------------------------- | ------------------------------------------------------- |
| `200 OK`                    | Software atualizado com sucesso.                        |
| `400 Bad Request`           | Erro de validação do DTO.                               |
| `404 Not Found`             | Software não encontrado.                                |
| `500 Internal Server Error` | Erro inesperado ou exceção gerada por regra de domínio. |

---

## 5. Adicionar nova versão

Adiciona uma nova versão a um software existente.


POST /api/Softwares/{id}/versoes


### URL


{{baseUrl}}/api/Softwares/{{softwareId}}/versoes


### Headers


Content-Type: application/json


### Body esperado


{
  "novaversao": "1.1.0"
}


### Validações

| Campo        | Regra                                                     |
| ------------ | --------------------------------------------------------- |
| `novaversao` | Obrigatório.                                              |
| `novaversao` | Não pode ser vazio ou conter apenas espaços.              |
| Software     | Não é possível adicionar versão a um software depreciado. |

### Comportamento de domínio

Ao adicionar uma nova versão:

* as versões ativas existentes serão depreciadas;
* a nova versão será criada como ativa.

### Resposta esperada


200 OK



{
  "id": "7bda7ca5-4ee9-4748-a17b-dcb1b8b203c6",
  "versao": "1.1.0",
  "dataLancamento": "2026-06-10T12:45:00Z",
  "situacao": 1
}


### Possíveis respostas

| Status                      | Descrição                                               |
| --------------------------- | ------------------------------------------------------- |
| `200 OK`                    | Versão criada com sucesso.                              |
| `400 Bad Request`           | Erro de validação do DTO, como `novaversao` ausente.    |
| `404 Not Found`             | Software não encontrado.                                |
| `500 Internal Server Error` | Erro inesperado ou exceção gerada por regra de domínio. |

---

## 6. Desativar software

Desativa um software existente.


POST /api/Softwares/{id}/desativar


### URL


{{baseUrl}}/api/Softwares/{{softwareId}}/desativar


### Body

Este endpoint não possui corpo na requisição.

### Comportamento de domínio

Ao desativar um software:

* o software passa para o status `Depreciado`;
* as versões ativas do software também são depreciadas;
* a data de desativação é preenchida automaticamente.

### Resposta esperada


204 No Content


### Possíveis respostas

| Status                      | Descrição                                                            |
| --------------------------- | -------------------------------------------------------------------- |
| `204 No Content`            | Software desativado com sucesso.                                     |
| `404 Not Found`             | Software não encontrado.                                             |
| `500 Internal Server Error` | Erro inesperado ou tentativa de desativar um software já depreciado. |
