# Sistema de Gestão de Tarefas

<p align="center">
  **Documentação da Arquitetura**
</p>

<p align="center">
  Uma aplicação web para gerenciamento de tarefas e categorias, desenvolvida com ASP.NET Core, Entity Framework Core e JavaScript.
</p>

<p align="center">
  ![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
  ![C#](https://img.shields.io/badge/C%23-Backend-239120?logo=csharp&logoColor=white)
  ![MySQL](https://img.shields.io/badge/MySQL-Database-4479A1?logo=mysql&logoColor=white)
  ![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
</p>

<p align="center">
  **Autor:** Ronyel Borges  
  **Repositório:** [Rborgxs/Sistema-de-Gestao-de-Tarefas](https://github.com/Rborgxs/Sistema-de-Gestao-de-Tarefas)
</p>

---

## Sumário

- [1. Visão geral](#1-visão-geral)
- [2. Visão arquitetural](#2-visão-arquitetural)
- [3. Organização do back-end](#3-organização-do-back-end)
  - [3.1. Camada de apresentação](#31-camada-de-apresentação-da-api)
  - [3.2. Contratos e validação](#32-contratos-e-validação)
  - [3.3. Regras de negócio](#33-regras-de-negócio)
  - [3.4. Persistência](#34-persistência)
- [4. Modelo de dados](#4-modelo-de-dados)
- [5. Autenticação e autorização](#5-autenticação-e-autorização)
- [6. Interface web e integração](#6-interface-web-e-integração)
- [7. Respostas HTTP e tratamento de erros](#7-respostas-http-e-tratamento-de-erros)
- [8. Segurança e proteção de configurações](#8-segurança-e-proteção-de-configurações)
- [9. Documentação e testes](#9-documentação-e-testes)
- [10. Tecnologias utilizadas](#10-tecnologias-utilizadas)

---

## 1. Visão geral

O **Sistema de Gestão de Tarefas** é uma aplicação web organizada em duas partes principais:

- **Back-end:** API REST responsável pelas regras de negócio, autenticação e acesso aos dados.
- **Front-end:** interface web responsável pela interação com o usuário e pelo consumo dos serviços disponibilizados pela API.

O back-end foi desenvolvido em ASP.NET Core com C#, utilizando Entity Framework Core para persistência em MySQL. A autenticação é baseada em JWT.

O front-end utiliza HTML, CSS, JavaScript e Bootstrap 5, realizando requisições HTTP e trocando informações com a API no formato JSON.

A separação entre interface, processamento das requisições, regras de negócio e persistência reduz o acoplamento entre as partes e facilita a manutenção e a evolução do sistema.

## 2. Visão arquitetural

A aplicação utiliza uma arquitetura em camadas, organizando as responsabilidades do back-end e separando a interface web da lógica de negócio.

```mermaid
flowchart TB
    U[Usuário] --> FE[Interface web<br/>HTML, CSS, JavaScript e Bootstrap]
    FE -->|HTTP / JSON / JWT| API[API REST<br/>ASP.NET Core]

    subgraph Backend[Back-end]
        API --> C[Controllers]
        C --> D[DTOs e validações]
        C --> S[Services]
        S --> R[Repositories]
        R --> EF[AppDbContext<br/>Entity Framework Core]
    end

    EF --> DB[(MySQL)]
    API -.-> MW[Middleware de tratamento de exceções]
    API -.-> AUTH[Autenticação e autorização JWT]
```

### Fluxo de uma operação

1. A interface envia uma requisição HTTP à API.
2. O controller recebe a requisição e trabalha com o DTO correspondente.
3. O service executa as regras de negócio e coordena a operação.
4. O repository consulta ou altera os dados por meio do `AppDbContext`.
5. O resultado retorna ao controller, que produz a resposta HTTP no formato definido pela API.

A autenticação e o tratamento global de exceções atuam transversalmente ao fluxo das requisições.

## 3. Organização do back-end

O back-end está localizado em `src/` e utiliza uma arquitetura em camadas, com responsabilidades separadas.

| Componente | Responsabilidade |
|---|---|
| `Controllers/` | Define os endpoints HTTP, recebe os parâmetros e encaminha as operações para os serviços. |
| `DTOs/` | Define os contratos de entrada e saída da API, incluindo validações e estruturas padronizadas de resposta. |
| `Models/` | Representa as entidades persistidas e os tipos utilizados pelo domínio, incluindo enumerações de prioridade e status. |
| `Services/` | Implementa as regras de negócio e coordena operações entre repositórios. |
| `Repositories/` | Encapsula consultas e operações de persistência, separando o acesso aos dados das regras de negócio. |
| `Data/` | Contém o `AppDbContext`, responsável pelo mapeamento das entidades, relacionamentos, índices e configurações do Entity Framework Core. |
| `Program.cs` | Configura serviços, injeção de dependência, autenticação, autorização, CORS, Swagger e pipeline HTTP. |

As dependências são registradas por injeção de dependência. Os controllers dependem das abstrações dos serviços, e os serviços utilizam as abstrações dos repositórios.

Essa organização permite alterar ou testar partes da aplicação com menor dependência de implementações específicas.

### 3.1. Camada de apresentação da API

Os controllers definem os recursos HTTP da aplicação:

| Controller | Funcionalidade |
|---|---|
| `AuthController` | Autenticação de usuários por login. |
| `UsuariosController` | Cadastro de usuários e consulta do perfil autenticado. |
| `TarefasController` | Consulta, criação, atualização, exclusão, filtros e alterações de estado das tarefas. |
| `CategoriasController` | Consulta, criação, atualização, ativação, desativação e exclusão de categorias. |

Os controllers recebem DTOs, delegam o processamento aos serviços e retornam os códigos HTTP adequados ao resultado.

### 3.2. Contratos e validação

Os DTOs evitam expor diretamente as entidades do banco como contratos da API. Eles definem quais campos podem ser recebidos ou enviados em cada operação.

As validações utilizam atributos do .NET, como obrigatoriedade, limites de tamanho, formatos e intervalos.

Algumas regras entre campos, como a consistência entre data de início e data de vencimento, são verificadas por validação customizada e também pelos serviços.

As enumerações de prioridade e status são representadas como texto no intercâmbio JSON e na persistência, evitando que o cliente dependa de valores numéricos internos.

### 3.3. Regras de negócio

Os serviços concentram regras que não devem ficar sob responsabilidade da interface ou dos controllers.

No gerenciamento de tarefas, isso inclui:

- Associar cada tarefa ao usuário autenticado.
- Validar a existência e a situação ativa da categoria selecionada.
- Validar datas e informações obrigatórias.
- Controlar transições permitidas entre os status.
- Registrar a conclusão e atualizar a data de modificação.
- Calcular indicadores, como tarefas atrasadas e vencimentos próximos.
- Aplicar filtros antes de retornar os resultados.

As regras são executadas no back-end. A interface pode oferecer validações para melhorar a experiência, mas não é considerada uma fronteira de segurança.

### 3.4. Persistência

Os repositórios acessam o banco por meio do `AppDbContext`. Esse contexto utiliza Entity Framework Core com o provedor MySQL e centraliza o mapeamento objeto-relacional.

O mapeamento define chaves primárias, campos obrigatórios, limites de tamanho, índices e relacionamentos.

O esquema do banco é criado e versionado por **migrations do Entity Framework Core**, geradas pelo próprio framework a partir do modelo definido no `AppDbContext`.

As principais operações são:

```bash
dotnet ef migrations add NomeDaMigration
dotnet ef database update
```

A API não cria banco nem tabelas automaticamente ao iniciar.

## 4. Modelo de dados

O domínio utiliza três entidades principais:

| Entidade | Finalidade | Relacionamentos |
|---|---|---|
| `Usuario` | Representa a conta que acessa o sistema. | Um usuário pode possuir várias tarefas. |
| `Tarefa` | Armazena título, descrição, prioridade, status e datas relacionadas à execução. | Cada tarefa pertence a um usuário e a uma categoria. |
| `Categoria` | Classifica as tarefas e contém nome, descrição, código, cor e estado de ativação. | Uma categoria pode estar associada a várias tarefas. |

### Relacionamentos

- **Usuário → Tarefas:** relacionamento um-para-muitos.
- **Categoria → Tarefas:** relacionamento um-para-muitos.

As chaves estrangeiras utilizam exclusão restrita, evitando a remoção de usuários ou categorias que ainda possuam tarefas associadas.

Outras características do modelo:

- Os campos de e-mail do usuário e código da categoria possuem índices únicos.
- As prioridades e os status da tarefa são definidos pelas enumerações `PrioridadeTarefa` e `StatusTarefa`.
- As categorias são compartilhadas no modelo atual da aplicação.
- As tarefas são associadas ao identificador do usuário que as criou.

## 5. Autenticação e autorização

A autenticação utiliza **JSON Web Tokens (JWT)**.

### Fluxo de autenticação

1. O usuário envia suas credenciais ao endpoint de login.
2. O serviço procura a conta pelo e-mail e verifica a senha com o `PasswordHasher` do ASP.NET Core.
3. Em caso de autenticação válida, o serviço de tokens gera um JWT com informações de identificação do usuário e dados de validade.
4. Nas requisições protegidas, a API valida assinatura, emissor, público-alvo e expiração do token.
5. A API também verifica se a conta associada ao token continua cadastrada e ativa.

As rotas de tarefas e categorias exigem autenticação. Nas operações sobre tarefas, o identificador do usuário é obtido das informações autenticadas, e o serviço verifica se a tarefa pertence a esse usuário antes de permitir sua consulta ou alteração.

O perfil do usuário também exige autenticação.

O controle implementado é baseado em autenticação e propriedade do recurso. O projeto não implementa uma matriz de perfis ou permissões por função (RBAC).

As categorias, por serem compartilhadas, seguem as permissões gerais do recurso autenticado.

### Proteção de senhas

As senhas não são armazenadas em texto puro. O cadastro aplica hash com o `PasswordHasher` do ASP.NET Core (PBKDF2 com salt), e o login verifica a senha informada em relação ao hash persistido.

## 6. Interface web e integração

O front-end está localizado em `frontend/` e é composto por páginas HTML, estilos complementares e módulos JavaScript.

| Arquivo | Responsabilidade |
|---|---|
| `index.html` | Tela de entrada, com opções de login e cadastro. |
| `app.html` | Área principal para visualização e gerenciamento de tarefas e categorias. |
| `css/estilo.css` | Estilos adicionais à estrutura visual fornecida pelo Bootstrap. |
| `js/config.js` | Configuração do endereço-base da API. |
| `js/api.js` | Funções comuns para realizar chamadas HTTP, enviar o token de autenticação e interpretar as respostas. |
| `js/login.js` | Comportamento da autenticação e do cadastro na interface. |
| `js/app.js` | Interação do painel, listagens, filtros e operações de gerenciamento. |

### Comunicação com a API

A comunicação ocorre por `fetch`, utilizando os métodos HTTP correspondentes às operações de leitura e escrita.

O módulo de comunicação centraliza:

- Cabeçalhos das requisições.
- Envio de dados JSON.
- Inclusão do token Bearer.
- Tratamento e interpretação das respostas.

O Bootstrap 5 fornece os componentes visuais e recursos responsivos, enquanto os estilos próprios ficam em CSS.

### Armazenamento do token

O armazenamento do token no navegador é feito pelo mecanismo `localStorage`.

Essa escolha é simples para a aplicação demonstrativa, mas exige atenção em relação a scripts executados na mesma origem, pois um token armazenado dessa forma pode ser acessado por JavaScript.

## 7. Respostas HTTP e tratamento de erros

As respostas usuais da API utilizam um envelope padronizado:

| Campo | Descrição |
|---|---|
| `sucesso` | Indica se a operação foi concluída. |
| `mensagem` | Apresenta uma descrição do resultado. |
| `dados` | Contém o resultado quando aplicável. |
| `erros` | Apresenta detalhes de validação quando aplicável. |

### Tratamento de exceções

O `ExceptionHandlingMiddleware` centraliza o tratamento de exceções.

- Exceções de negócio são convertidas para os códigos HTTP definidos por suas classes.
- Conflitos de persistência são tratados como conflito.
- Erros inesperados são registrados no log e retornam uma mensagem genérica ao cliente.

### Códigos HTTP utilizados

| Código | Significado |
|---|---|
| `200` | Operação realizada com sucesso. |
| `201` | Recurso criado. |
| `204` | Operação concluída sem conteúdo de retorno. |
| `400` | Requisição inválida. |
| `401` | Não autenticado. |
| `403` | Acesso proibido. |
| `404` | Recurso não encontrado. |
| `409` | Conflito. |
| `500` | Erro interno do servidor. |

## 8. Segurança e proteção de configurações

O projeto aplica algumas medidas de segurança na camada da aplicação:

- Hash de senhas com o `PasswordHasher` do ASP.NET Core.
- Autenticação JWT com validação de assinatura, emissor, público-alvo e validade.
- Verificação de conta ativa durante a validação do token.
- Proteção das rotas que exigem usuário autenticado.
- Verificação de propriedade nas operações sobre tarefas.
- Validações no servidor para os dados recebidos.
- Respostas genéricas para erros inesperados, sem retornar detalhes internos da exceção ao cliente.

### Configurações sensíveis

A chave de assinatura JWT e a senha do MySQL são lidas da configuração:

- `appsettings.Development.json`, ignorado pelo Git.
- User Secrets.
- Variáveis de ambiente.

Essas informações não devem ser armazenadas diretamente no repositório.

A chave JWT não é exibida no Swagger nem enviada ao navegador.

### 8.1. Considerações antes de uma implantação pública

A configuração atual é apropriada para desenvolvimento e demonstração, mas não deve ser considerada uma configuração final de produção.

Antes de disponibilizar o sistema publicamente, é necessário revisar os seguintes pontos:

| Aspecto | Consideração |
|---|---|
| **CORS** | A política atual permite somente as origens locais usadas pelo front-end durante o desenvolvimento (`localhost:5500` e `127.0.0.1:5500`). Em produção, a lista deve ser ajustada para os domínios reais da aplicação. |
| **Token no navegador** | O front-end utiliza `localStorage`. Para cenários com requisitos de segurança mais elevados, deve-se avaliar uma estratégia de sessão que reduza a exposição do token a JavaScript, como cookies `HttpOnly`, `Secure` e `SameSite`, conforme a arquitetura de implantação. |
| **HTTPS** | A comunicação entre navegador e API deve ser protegida por HTTPS em ambientes publicados. |
| **Swagger** | A documentação está habilitada no pipeline atual. Em produção, o acesso deve ser limitado ou protegido conforme a política do ambiente. |
| **Banco de dados** | O esquema é evoluído por migrations geradas e aplicadas com as ferramentas do Entity Framework Core. Em produção, a aplicação das migrations deve ser feita por um processo de implantação controlado, com uma conta de banco de privilégios mínimos. |
| **Segredos** | A chave JWT e as credenciais do banco ficam em `appsettings.Development.json`, que é ignorado pelo Git, e não no repositório. Em implantações reais, use um mecanismo centralizado de segredos e rotacione credenciais expostas. |

Esses pontos distinguem os mecanismos já presentes no código das medidas adicionais necessárias para uma implantação pública mais robusta.

## 9. Documentação e testes

### Swagger / OpenAPI

O Swagger/OpenAPI descreve os endpoints e permite visualizar os contratos de requisição e resposta.

A configuração inclui o esquema Bearer para representar a autenticação JWT durante os testes.

### Postman

A pasta `postman/` contém uma coleção de requisições e um ambiente local para apoiar a verificação dos fluxos da API.

A coleção inclui testes associados às respostas, mas a presença dos arquivos não substitui a execução e a conferência dos resultados em um ambiente funcional.

## 10. Tecnologias utilizadas

| Área | Tecnologias |
|---|---|
| **Back-end** | C#, ASP.NET Core e .NET 10 |
| **Persistência** | Entity Framework Core e MySQL (provedor Pomelo) |
| **Segurança** | JWT e PasswordHasher (ASP.NET Core) |
| **Documentação da API** | Swagger / OpenAPI |
| **Front-end** | HTML5, CSS3, JavaScript e Bootstrap 5 |
| **Testes de requisições** | Postman |

---

<p align="center">
  Desenvolvido por **Ronyel Borges**
</p>

<p align="center">
  Sistema de Gestão de Tarefas
</p>