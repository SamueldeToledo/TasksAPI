# Arquitetura do front-end

## Objetivo

Aplicação Vue para autenticar usuários e gerenciar contatos por meio da API TaskManipulator. A tela foi dividida entre componentes de apresentação e o componente raiz, que coordena chamadas à API e o estado da sessão.

## Tecnologias

- Vue 3 com Composition API e TypeScript.
- PrimeVue com tema Aura para controles de formulário, tabela, diálogo e paginação.
- Vite para build e execução local.
- Fetch API para chamadas HTTP.
- CSS próprio para o layout responsivo da aplicação.

## Organização

~~~text
taskmanipulator-web/
├── src/
│   ├── components/
│   │   ├── ContactDialog.vue       # Formulário reutilizável de criação e edição
│   │   ├── ContactFilters.vue      # Filtros de nome, e-mail e telefone
│   │   ├── ContactsTable.vue       # Tabela e ações de cada contato
│   │   └── PaginationControls.vue  # Paginação e tamanho da página
│   ├── services/
│   │   └── api.ts                  # Fetch, erros, sessão e endpoints
│   ├── types/
│   │   └── contact.ts              # Tipos de contato, autenticação e paginação
│   ├── App.vue                     # Sessão, estado da página e coordenação dos componentes
│   ├── main.ts                     # Inicialização do Vue e configuração PrimeVue
│   └── style.css                   # Layout, componentes e responsividade
├── vite.config.ts                  # Proxy local para a API .NET
└── FRONTEND-ARCHITECTURE.md        # Este documento
~~~

## Responsabilidades dos componentes

- ContactDialog contém a validação do formulário e emite os dados para criar ou atualizar um contato.
- ContactFilters controla os campos de pesquisa e emite alterações, busca e limpeza de filtros.
- ContactsTable exibe estados carregando/vazio, os contatos e ações de criar, editar e excluir.
- PaginationControls exibe a paginação do servidor e emite a página e o tamanho solicitados.
- App.vue coordena autenticação, chamadas do serviço HTTP, estado da lista e notificações.

Os componentes recebem dados por props e comunicam ações por eventos. Assim, a interface pode ser dividida sem mover as regras de integração com a API para dentro de cada componente.

## Fluxo

~~~text
App.vue
  ├── ContactFilters ─────── emite filtros e busca
  ├── ContactsTable ──────── emite criar, editar e excluir
  ├── PaginationControls ─── emite página e tamanho
  └── ContactDialog ──────── valida e emite dados do contato
           │
           ▼
       services/api.ts
           │ /api/...
           ▼
       Proxy do Vite
           │
           ▼
       API .NET / SQL Server
~~~

## Execução local

Inicie a API com o perfil HTTPS na raiz do repositório:

~~~powershell
dotnet run --project .\TaskManipulator.Api\TaskManipulator.Api.csproj --launch-profile https
~~~

Em outro terminal, na pasta taskmanipulator-web:

~~~powershell
npm.cmd install
npm.cmd run dev
~~~

A interface fica disponível em http://localhost:5173. O proxy local encaminha /api para https://localhost:7241; secure: false é usado somente para aceitar o certificado de desenvolvimento local.

O script dev compila e serve a prévia estática por causa do caractere # no caminho atual. Para usar o servidor Vite com atualização automática, mantenha o repositório em um caminho sem esse caractere.

## Sessão e segurança

O token JWT e o nome do usuário ficam em localStorage para manter a sessão após atualizar a página. O token é enviado no cabeçalho Authorization às rotas protegidas. A chave JWT e o pepper permanecem no backend e não são enviados ao navegador.

## Transparência

O front-end foi construído com auxílio de inteligência artificial (IA).
