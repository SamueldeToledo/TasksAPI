# Arquitetura do front-end

## Objetivo

Interface web para autenticar usuários e gerenciar contatos pela API local do TaskManipulator. A implementação foi mantida direta: uma tela principal, um serviço HTTP e tipos compartilhados, sem biblioteca de componentes ou gerenciamento global de estado.

## Tecnologias

- Vue 3 com Composition API e componentes de arquivo único.
- TypeScript para os contratos da API e os estados da interface.
- Vite para desenvolvimento e build.
- CSS próprio, responsivo, sem dependência de kit visual.
- Fetch API para chamadas HTTP.

## Organização

~~~text
taskmanipulator-web/
├── src/
│   ├── App.vue                 # Acesso, listagem, filtros e operações de contato
│   ├── main.ts                 # Inicialização do Vue e estilos globais
│   ├── style.css               # Layout, componentes e responsividade
│   ├── services/
│   │   └── api.ts              # Fetch, erros, sessão e endpoints
│   └── types/
│       └── contact.ts          # Tipos de contato, autenticação e paginação
├── vite.config.ts              # Proxy local para a API .NET
└── FRONTEND-ARCHITECTURE.md    # Este documento
~~~

## Fluxo de dados

~~~text
Navegador (Vue)
   │ solicita /api/...
   ▼
Vite em http://localhost:5173
   │ proxy de desenvolvimento
   ▼
API .NET em https://localhost:7241
   │ EF Core
   ▼
SQL Server local
~~~

A página chama funções de src/services/api.ts. O serviço HTTP interpreta erros, envia o token JWT nas rotas protegidas e converte os dados para os tipos da API. A listagem envia filtros e paginação para o servidor; o navegador recebe apenas a página solicitada.

## Rotas usadas

- POST /api/Authentication/register — criar usuário.
- POST /api/Authentication/login — autenticar e receber o JWT.
- GET /api/Contatos?pageNumber=1&pageSize=10&nome=...&email=...&telefone=... — listar, filtrar e paginar contatos.
- POST /api/Contatos — cadastrar contato.
- PUT /api/Contatos — atualizar contato pelo ID.
- DELETE /api/Contatos — remover contato enviando { "id": 1 } no corpo.

As operações de contatos enviam Authorization: Bearer <token>. Rotas, nomes dos campos e formato da resposta paginada acompanham os controllers e DTOs atuais da API.

## Execução local

Abra dois terminais.

1. Inicie a API usando o perfil HTTP:

~~~powershell
Set-Location 'C:\Projects\C#\TasksAPI'
dotnet run --project .\TaskManipulator.Api\TaskManipulator.Api.csproj --launch-profile https
~~~

2. Inicie o front em outro terminal:

~~~powershell
Set-Location 'C:\Projects\C#\TasksAPI\taskmanipulator-web'
npm.cmd install
npm.cmd run dev
~~~

Abra http://localhost:5173. O proxy do Vite envia chamadas /api para https://localhost:7241. Isso evita configurar CORS para chamadas locais.

Se a API usar outra porta, defina VITE_API_PROXY_TARGET antes de iniciar o Vite, por exemplo http://localhost:6000.

## Sessão e segurança

O token JWT e o nome do usuário ficam em localStorage para manter a sessão após atualizar a página. O token é enviado no cabeçalho de autorização às rotas protegidas. A chave de assinatura JWT e o pepper permanecem no backend e não são enviados ao navegador.

O armazenamento no navegador é uma escolha simples para este projeto de demonstração local. Em produção, a estratégia de autenticação e armazenamento deve ser adequada ao ambiente.

## Observação sobre o caminho

O caminho atual inclui # em C:\Projects\C#\TasksAPI. O servidor de desenvolvimento padrão do Vite pode falhar nesse caminho ao resolver módulos. Para manter o repositório no local atual, o comando npm.cmd run dev compila e serve a versão estática pela prévia do Vite; alterações no código exigem novo build. Para usar o servidor Vite com atualização automática, mova ou clone o repositório para um caminho sem #, como C:\Projects\TasksAPI.
