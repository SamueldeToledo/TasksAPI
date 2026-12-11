# Documentação da API TaskManipulator

API REST em ASP.NET Core para autenticação e gerenciamento de contatos. As requisições e respostas usam JSON.

## Executar localmente

Na raiz do repositório, inicie a API usando o perfil HTTPS:

~~~powershell
dotnet run --project .\TaskManipulator.Api\TaskManipulator.Api.csproj --launch-profile https
~~~

A API fica disponível em:

- HTTPS: https://localhost:7241
- HTTP: http://localhost:5199
- Swagger: https://localhost:7241/swagger/index.html

O perfil HTTPS também inicia o endereço HTTP. Para chamadas locais do front-end, o proxy Vite deve apontar para https://localhost:7241. O proxy usa secure: false para aceitar o certificado de desenvolvimento local; essa configuração é destinada somente ao desenvolvimento.

A API usa SQL Server. Antes de iniciar, configure a conexão definida em ConnectionStrings:BloggingDatabase e aplique as migrations do projeto Infrastructure, se necessário:

~~~powershell
dotnet ef database update --project .\TaskManipulator.Infraestructure\TaskManipulator.Infraestructure.csproj --startup-project .\TaskManipulator.Api\TaskManipulator.Api.csproj
~~~

## Formato de autenticação

As rotas de autenticação são públicas. As rotas de contatos exigem um JWT válido no cabeçalho:

~~~http
Authorization: Bearer <token>
~~~

O endpoint de login retorna um token com validade de três horas.

## Autenticação

### Criar usuário

~~~http
POST /api/Authentication/register
Content-Type: application/json

{
  "nome": "samuel",
  "senha": "SenhaForte!123"
}
~~~

A senha precisa ter pelo menos 8 caracteres, uma letra maiúscula, um número e um caractere especial.

Respostas:

- 200 OK: usuário criado.
- 400 Bad Request: nome ou senha inválidos.
- 409 Conflict: já existe um usuário com esse nome.

### Entrar

~~~http
POST /api/Authentication/login
Content-Type: application/json

{
  "nome": "samuel",
  "senha": "SenhaForte!123"
}
~~~

Resposta 200 OK:

~~~json
{
  "id": 1,
  "nome": "samuel",
  "token": "<jwt>"
}
~~~

Credenciais inválidas retornam 400 Bad Request.

## Contatos

Todas as rotas desta seção exigem o cabeçalho Authorization com o JWT retornado pelo login.

### Listar, filtrar e paginar

~~~http
GET /api/Contatos?pageNumber=1&pageSize=10&nome=ana&email=example.com&telefone=11
Authorization: Bearer <token>
~~~

Parâmetros opcionais:

| Parâmetro | Tipo | Descrição |
| --- | --- | --- |
| pageNumber | inteiro | Página solicitada. Padrão 1; valores menores são ajustados para 1. |
| pageSize | inteiro | Itens por página. Padrão 10; limitado ao intervalo de 1 a 100. |
| id | inteiro | Filtra pelo ID quando maior que zero. |
| nome | texto | Filtra por trecho do nome. |
| email | texto | Filtra por trecho do e-mail. |
| telefone | texto | Filtra por trecho do telefone. |
| datCri | data | Filtra pela data de criação, no formato ISO 8601. |
| datAlt | data | Filtra pela data de alteração, no formato ISO 8601. |

Os filtros de texto podem ser combinados. Os campos de data consideram o dia informado. A consulta é ordenada pelo ID antes de aplicar a paginação.

Resposta 200 OK:

~~~json
{
  "items": [
    {
      "id": 1,
      "nome": "Ana Souza",
      "email": "ana@example.com",
      "telefone": "(11) 99999-9999",
      "datCri": "2026-12-11T12:00:00Z",
      "datAlt": "2026-12-11T12:00:00Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
~~~

### Cadastrar contato

~~~http
POST /api/Contatos
Authorization: Bearer <token>
Content-Type: application/json

{
  "nome": "Ana Souza",
  "email": "ana@example.com",
  "telefone": "(11) 99999-9999"
}
~~~

Nome, e-mail e telefone devem ser informados. O e-mail precisa estar em formato válido. O telefone aceita números brasileiros com DDD, com ou sem o código do país 55, espaços, parênteses e hífen. Exemplos aceitos: (11) 99999-9999 e +55 (11) 3333-4444.

Resposta 200 OK: contato criado, incluindo ID e datas de criação e alteração.

Respostas 400 Bad Request: nome ausente ou e-mail/telefone inválidos.

### Atualizar contato

A atualização é parcial: envie o ID e somente os campos que deseja alterar. Campos omitidos ou nulos permanecem sem alteração.

~~~http
PUT /api/Contatos
Authorization: Bearer <token>
Content-Type: application/json

{
  "id": 1,
  "telefone": "(11) 98888-7777"
}
~~~

É necessário informar um ID positivo e pelo menos um campo para atualizar. Os campos enviados não podem ser vazios; e-mail e telefone são validados quando enviados.

Respostas:

- 200 OK: contato atualizado.
- 400 Bad Request: ID, campos ou valores inválidos.
- 404 Not Found: contato não encontrado.

### Excluir contato

O ID é enviado no corpo da requisição:

~~~http
DELETE /api/Contatos
Authorization: Bearer <token>
Content-Type: application/json

{
  "id": 1
}
~~~

Resposta 200 OK quando a operação é concluída.

## Erros

As validações dos controllers retornam 400 Bad Request. Requisições sem token válido para uma rota protegida retornam 401 Unauthorized. Uma tentativa de cadastro com nome já utilizado retorna 409 Conflict.

Exceções não tratadas são registradas pela API e retornam 500 Internal Server Error com uma resposta semelhante a:

~~~json
{
  "status": 500,
  "title": "Ocorreu um erro interno.",
  "traceId": "<identificador>"
}
~~~

O traceId pode ser usado para localizar a ocorrência nos logs da API.
