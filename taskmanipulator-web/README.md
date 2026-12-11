# Taskmanipulator Web

Front-end em Vue 3 e TypeScript para autenticação e gerenciamento de contatos da API TaskManipulator.

## Executar localmente

Abra um terminal para iniciar a API:

~~~powershell
Set-Location 'C:\Projects\C#\TasksAPI'
dotnet run --project .\TaskManipulator.Api\TaskManipulator.Api.csproj --launch-profile http
~~~

Em outro terminal, inicie o front:

~~~powershell
Set-Location 'C:\Projects\C#\TasksAPI\taskmanipulator-web'
npm.cmd install
npm.cmd run dev
~~~

A tela fica disponível em http://localhost:5173. O proxy local encaminha as chamadas /api para http://localhost:5199.

O script dev compila e serve a prévia estática por causa do caractere # no caminho atual; para usar o Vite com atualização automática, mantenha o repositório em um caminho sem esse caractere.

## Arquitetura

Consulte FRONTEND-ARCHITECTURE.md para ver as camadas, o fluxo de dados e os endpoints usados.