# Arquitetura — Sistema de Gestão de Tarefas

**Autor:** Ronyel Borges  
**Repositório:** [Rborgxs/Sistema-de-Gestao-de-Tarefas](https://github.com/Rborgxs/Sistema-de-Gestao-de-Tarefas)

## 1. Visão geral

O Sistema de Gestão de Tarefas é uma aplicação web organizada em duas partes principais: uma API REST, responsável pelas regras de negócio e pelo acesso aos dados, e uma interface web, responsável pela interação com o usuário.

O back-end foi desenvolvido em ASP.NET Core com C#, utilizando Entity Framework Core para persistência em MySQL. A autenticação é baseada em JWT. O front-end utiliza HTML, CSS, JavaScript e Bootstrap 5 e consome a API por requisições HTTP, com troca de dados no formato JSON.

A separação entre interface, processamento das requisições, regras de negócio e persistência reduz o acoplamento entre as partes e facilita a manutenção e a evolução do sistema.

## 2. Visão arquitetural

```mermaid
flowchart TB
    U[Usuário] --> FE[Interface web\nHTML, CSS, JavaScript e Bootstrap]
    FE -->|HTTP / JSON / JWT| API[API REST\nASP.NET Core]

    subgraph Backend[Back-end]
        API --> C[Controllers]
        C --> D[DTOs e validações]
        C --> S[Services]
        S --> R[Repositories]
        R --> EF[AppDbContext\nEntity Framework Core]
    end

    EF --> DB[(MySQL)]
    API -.-> MW[Middleware de tratamento de exceções]
    API -.-> AUTH[Autenticação e autorização JWT]
```

O fluxo habitual de uma operação é:

1. A interface envia uma requisição HTTP à API.
2. O controller recebe a requisição e trabalha com o DTO correspondente.
3. O service executa as regras de negócio e coordena a operação.
4. O repository consulta ou altera os dados por meio do `AppDbContext`.
5. O resultado retorna ao controller, que produz a resposta HTTP no formato definido pela API.

A autenticação e o tratamento global de exceções atuam transversalmente ao fluxo das requisições.

## 3. Organização do back-end

O back-end está localizado em `src/` e utiliza uma arquitetura em camadas, com responsabilidades separadas:

| Componente | Responsabilidade |
|---|---|
| `Controllers/` | Define os endpoints HTTP, recebe os parâmetros e encaminha as operações para os serviços. Não concentra as regras principais do domínio. |
| `DTOs/` | Define os contratos de entrada e saída da API. Contém validações dos dados recebidos e estruturas padronizadas de resposta. |
| `Models/` | Representa as entidades persistidas e os tipos utilizados pelo domínio, incluindo enumerações de prioridade e status. |
| `Services/` | Implementa as regras de negócio, coordena operações entre repositórios e aplica verificações relacionadas às tarefas, categorias e autenticação. |
| `Repositories/` | Encapsula consultas e operações de persistência, separando o acesso aos dados das regras de negócio. |
| `Data/` | Contém o `AppDbContext`, responsável por mapear as entidades, relacionamentos, índices e configurações do Entity Framework Core. |
| `Program.cs` | Configura os serviços, a injeção de dependência, autenticação, autorização, CORS, Swagger e pipeline HTTP. Lê a chave JWT e a conexão com o banco da configuração. |

As dependências são registradas por injeção de dependência. Os controllers dependem das abstrações dos serviços, e os serviços utilizam as abstrações dos repositórios. Essa organização permite alterar ou testar partes da aplicação com menor dependência de implementações específicas.

### 3.1. Camada de apresentação da API

Os controllers definem os recursos HTTP da aplicação:

- `AuthController`: autenticação de usuários por login.
- `UsuariosController`: cadastro de usuários e consulta do perfil autenticado.
- `TarefasController`: operações de consulta, criação, atualização, exclusão, filtros e alterações de estado das tarefas.
- `CategoriasController`: operações de consulta, criação, atualização, ativação, desativação e exclusão de categorias.

Os controllers recebem DTOs, delegam o processamento aos serviços e retornam os códigos HTTP adequados ao resultado.

### 3.2. Contratos e validação

Os DTOs evitam expor diretamente as entidades do banco como contratos da API. Eles definem quais campos podem ser recebidos ou enviados em cada operação.

As validações utilizam atributos do .NET, como obrigatoriedade, limites de tamanho, formatos e intervalos. Algumas regras entre campos, como a consistência entre data de início e data de vencimento, são verificadas por validação customizada e também pelos serviços.

As enumerações de prioridade e status são representadas como texto no intercâmbio JSON e na persistência, evitando que o cliente dependa de valores numéricos internos.

### 3.3. Regras de negócio

Os serviços concentram regras que não devem ficar sob responsabilidade da interface ou dos controllers. No gerenciamento de tarefas, isso inclui:

- associar cada tarefa ao usuário autenticado;
- validar a existência e a situação ativa da categoria selecionada;
- validar datas e informações obrigatórias;
- controlar transições permitidas entre os status;
- registrar a conclusão e atualizar a data de modificação;
- calcular indicadores, como tarefas atrasadas e vencimentos próximos;
- aplicar filtros antes de retornar os resultados.

As regras são executadas no back-end. A interface pode oferecer validações para melhorar a experiência, mas não é considerada uma fronteira de segurança.

### 3.4. Persistência

Os repositórios acessam o banco por meio do `AppDbContext`. Esse contexto utiliza Entity Framework Core com o provedor MySQL e centraliza o mapeamento objeto-relacional.

O mapeamento define chaves primárias, campos obrigatórios, limites de tamanho, índices e relacionamentos. As operações de inclusão, alteração e exclusão são persistidas pelo Entity Framework Core.

O esquema do banco é criado e versionado por **migrations** do Entity Framework Core, geradas pelo próprio framework (`dotnet ef migrations add` e `dotnet ef database update`) a partir do modelo definido no `AppDbContext`. A API não cria banco nem tabelas ao iniciar.

## 4. Modelo de dados

O domínio utiliza três entidades principais:

| Entidade | Finalidade | Relacionamentos |
|---|---|---|
| `Usuario` | Representa a conta que acessa o sistema. | Um usuário pode possuir várias tarefas. |
| `Tarefa` | Armazena título, descrição, prioridade, status e datas relacionadas à execução. | Cada tarefa pertence a um usuário e a uma categoria. |
| `Categoria` | Classifica as tarefas e contém nome, descrição, código, cor e estado de ativação. | Uma categoria pode estar associada a várias tarefas. |

O relacionamento entre usuário e tarefa é de um-para-muitos. O relacionamento entre categoria e tarefa também é de um-para-muitos. As chaves estrangeiras utilizam exclusão restrita, evitando a remoção de usuários ou categorias que ainda possuam tarefas associadas.

Os campos de e-mail do usuário e código da categoria possuem índices únicos. As prioridades e os status da tarefa são definidos por enumerações (`PrioridadeTarefa` e `StatusTarefa`).

As categorias são compartilhadas no modelo atual da aplicação; elas não possuem vínculo de propriedade com um usuário específico. Já as tarefas são associadas ao identificador do usuário que as criou.

## 5. Autenticação e autorização

A autenticação utiliza JSON Web Tokens (JWT). O fluxo implementado é composto por:

1. O usuário envia suas credenciais ao endpoint de login.
2. O serviço procura a conta pelo e-mail e verifica a senha com o `PasswordHasher` do ASP.NET Core.
3. Em caso de autenticação válida, o serviço de tokens gera um JWT com informações de identificação do usuário e dados de validade.
4. Nas requisições protegidas, a API valida assinatura, emissor, público-alvo e expiração do token.
5. A API também verifica se a conta associada ao token continua cadastrada e ativa.

As rotas de tarefas e categorias exigem autenticação. Nas operações sobre tarefas, o identificador do usuário é obtido das informações autenticadas, e o serviço verifica se a tarefa pertence a esse usuário antes de permitir sua consulta ou alteração. O perfil do usuário também exige autenticação.

O controle implementado é baseado em autenticação e propriedade do recurso. O projeto não implementa uma matriz de perfis ou permissões por função (RBAC). As categorias, por serem compartilhadas, seguem as permissões gerais do recurso autenticado.

As senhas não são armazenadas em texto puro: o cadastro aplica hash com o `PasswordHasher` do ASP.NET Core (PBKDF2 com salt), e o login verifica a senha informada em relação ao hash persistido.

## 6. Interface web e integração

O front-end está localizado em `frontend/` e é composto por páginas HTML, estilos complementares e módulos JavaScript:

- `index.html`: tela de entrada, com opções de login e cadastro.
- `app.html`: área principal para visualização e gerenciamento de tarefas e categorias.
- `css/estilo.css`: estilos adicionais à estrutura visual fornecida pelo Bootstrap.
- `js/config.js`: configuração do endereço-base da API.
- `js/api.js`: funções comuns para realizar chamadas HTTP, enviar o token de autenticação e interpretar as respostas.
- `js/login.js`: comportamento da autenticação e do cadastro na interface.
- `js/app.js`: interação do painel, listagens, filtros e operações de gerenciamento.

A comunicação ocorre por `fetch`, utilizando os métodos HTTP correspondentes às operações de leitura e escrita. O módulo de comunicação centraliza cabeçalhos, envio de JSON, inclusão do token Bearer e tratamento das respostas. O Bootstrap 5 fornece os componentes visuais e recursos responsivos; os estilos próprios ficam em CSS.

O armazenamento do token no navegador é feito pelo mecanismo `localStorage`. Essa escolha é simples para a aplicação demonstrativa, mas exige atenção em relação a scripts executados na mesma origem, pois um token armazenado dessa forma pode ser acessado por JavaScript.

## 7. Respostas HTTP e tratamento de erros

As respostas usuais da API utilizam um envelope padronizado com:

- `sucesso`: indica se a operação foi concluída;
- `mensagem`: apresenta uma descrição do resultado;
- `dados`: contém o resultado quando aplicável;
- `erros`: apresenta detalhes de validação quando aplicável.

O `ExceptionHandlingMiddleware` centraliza o tratamento de exceções. Exceções de negócio são convertidas para os códigos HTTP definidos por suas classes; conflitos de persistência são tratados como conflito; erros inesperados são registrados no log e retornam uma mensagem genérica ao cliente.

Entre os códigos utilizados estão `200`, `201`, `204`, `400`, `401`, `403`, `404`, `409` e `500`. A resposta `204 No Content`, por exemplo, é utilizada quando uma exclusão é concluída sem conteúdo de retorno.

## 8. Segurança e proteção de configurações

O projeto aplica algumas medidas de segurança na camada da aplicação:

- hash de senhas com o `PasswordHasher` do ASP.NET Core;
- autenticação JWT com validação de assinatura, emissor, público-alvo e validade;
- verificação de conta ativa durante a validação do token;
- proteção das rotas que exigem usuário autenticado;
- verificação de propriedade nas operações sobre tarefas;
- validações no servidor para dados recebidos;
- respostas genéricas para erros inesperados, sem retornar detalhes internos da exceção ao cliente.

A chave de assinatura JWT e a senha do MySQL são lidas da configuração (`appsettings.Development.json`, ignorado pelo Git, user-secrets ou variáveis de ambiente) e não ficam no repositório. A chave não é exibida no Swagger nem enviada ao navegador.

### 8.1. Considerações antes de uma implantação pública

A configuração atual é apropriada para desenvolvimento e demonstração, mas não deve ser considerada uma configuração final de produção. Antes de disponibilizar o sistema publicamente, é necessário revisar pelo menos os seguintes pontos:

- **CORS:** a política atual permite somente as origens locais usadas pelo front-end durante o desenvolvimento (`localhost:5500` e `127.0.0.1:5500`). Em produção, a lista deve ser ajustada para os domínios reais da aplicação.
- **Token no navegador:** o front-end utiliza `localStorage`. Para cenários com requisitos de segurança mais elevados, deve-se avaliar uma estratégia de sessão que reduza a exposição do token a JavaScript, como cookies `HttpOnly`, `Secure` e `SameSite`, conforme a arquitetura de implantação.
- **HTTPS:** a comunicação entre navegador e API deve ser protegida por HTTPS em ambientes publicados.
- **Swagger:** a documentação está habilitada no pipeline atual. Em produção, o acesso deve ser limitado ou protegido conforme a política do ambiente.
- **Banco de dados:** o esquema é evoluído por migrations geradas e aplicadas com as ferramentas do Entity Framework Core. Em produção, a aplicação das migrations deve ser feita por um processo de implantação controlado, com uma conta de banco de privilégios mínimos.
- **Segredos:** a chave JWT e as credenciais do banco ficam em `appsettings.Development.json`, que é ignorado pelo Git, e não no repositório. Em implantações reais, use um mecanismo centralizado de segredos e rotacione credenciais expostas.

Esses pontos distinguem os mecanismos já presentes no código das medidas adicionais necessárias para uma implantação pública mais robusta.

## 9. Documentação e testes

O Swagger/OpenAPI descreve os endpoints e permite visualizar os contratos de requisição e resposta. A configuração inclui o esquema Bearer para representar a autenticação JWT durante os testes.

A pasta `postman/` contém uma coleção de requisições e um ambiente local para apoiar a verificação dos fluxos da API. A coleção inclui testes associados às respostas, mas a presença dos arquivos não substitui a execução e a conferência dos resultados em um ambiente funcional.

## 10. Tecnologias utilizadas

| Área | Tecnologias |
|---|---|
| Back-end | C#, ASP.NET Core e .NET 10 |
| Persistência | Entity Framework Core e MySQL (provedor Pomelo) |
| Segurança | JWT e PasswordHasher (ASP.NET Core) |
| Documentação da API | Swagger / OpenAPI |
| Front-end | HTML5, CSS3, JavaScript e Bootstrap 5 |
| Testes de requisições | Postman |

---

Este documento descreve a organização e as decisões arquiteturais representadas no código do projeto. Ele não contém credenciais, tokens ou valores de configuração privados.
