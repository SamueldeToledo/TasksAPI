# TaskManipulator

API REST para autenticação e gerenciamento de contatos, com persistência em SQL Server, paginação e filtros. O repositório também contém um front-end em Vue 3 e TypeScript.

## Documentação

- [Documentação da API](docs/API.md): execução, autenticação, endpoints, filtros, paginação, exemplos e respostas.
- [Arquitetura do front-end](taskmanipulator-web/FRONTEND-ARCHITECTURE.md): tecnologias, estrutura e fluxo da aplicação.
- [README do front-end](taskmanipulator-web/README.md): instruções de execução local.

## Executar a API

Requer o SDK .NET 11 e uma instância do SQL Server configurada.

~~~powershell
dotnet run --project .\TaskManipulator.Api\TaskManipulator.Api.csproj --launch-profile https
~~~

Swagger: https://localhost:7241/swagger/index.html

O perfil HTTPS também disponibiliza a API em http://localhost:5199. Configure a conexão SQL Server pela chave ConnectionStrings:BloggingDatabase.

## Executar os testes

~~~powershell
dotnet test .\TaskManipulator.sln
~~~

## Transparência sobre o front-end

O front-end foi construído com auxílio de inteligência artificial (IA).
