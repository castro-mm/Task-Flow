# TaskFlow — contexto e especificações

Este arquivo registra a especificação inicial do TaskFlow, escolhida como o projeto atual da trilha de portfólio. Use-o como referência nas próximas etapas de desenvolvimento. Requisitos ainda não definidos devem ser tratados como decisões em aberto, não como comportamento já aprovado.

## Objetivo

Construir uma aplicação pequena, mas completa, para cadastrar tarefas, organizar atividades e acompanhar seu andamento. O projeto deve demonstrar a integração entre interface web, API e banco de dados, além de modelagem, validações, testes e documentação. Não deve ser apenas um CRUD sem um problema e um fluxo de uso claros.

## Funcionalidades previstas

- Cadastrar, consultar, editar e excluir tarefas.
- Organizar tarefas por categorias.
- Definir prioridade baixa, média ou alta.
- Controlar os estados pendente, em andamento e concluída.
- Pesquisar, filtrar e paginar tarefas.
- Exibir um painel simples com a quantidade de tarefas por estado.

## Stack sugerida

As versões abaixo são referências e podem ser ajustadas para versões estáveis compatíveis no momento do desenvolvimento.

- Back-end: .NET 9+ / ASP.NET Core Web API e C#.
- Front-end: Angular 20+, TypeScript, Angular Material e Tailwind CSS.
- Banco de dados: Microsoft SQL Server com Entity Framework Core.
- Integração: API REST, HTTP e JSON.
- Qualidade: xUnit, validações e testes automatizados.
- Colaboração: Git e GitHub.

## Etapas de desenvolvimento

1. **Banco de dados:** modelar tarefas, categorias e prioridades; definir tabelas, chaves primárias e estrangeiras, restrições e dados iniciais.
2. **Back-end:** criar a API com operações GET, POST, PUT e DELETE; separar contratos de entrada e saída e validar os dados recebidos.
3. **Front-end:** criar telas de listagem, cadastro e edição em Angular; usar Reactive Forms e componentes reutilizáveis quando fizer sentido.
4. **Integração:** consumir a API pelo Angular e tratar carregamento, sucesso, erros de validação e falhas de comunicação.
5. **Qualidade:** adicionar filtros, paginação, validações e testes unitários relevantes para as regras implementadas.
6. **Publicação:** documentar configuração e execução local e preparar o repositório com imagens das telas.

Cada etapa deve gerar uma entrega verificável; commits pequenos e objetivos são recomendados.

## Critérios mínimos de conclusão

- O usuário consegue criar, consultar, editar e excluir tarefas.
- Os dados permanecem no SQL Server após reiniciar a aplicação.
- A interface apresenta mensagens claras de sucesso, validação e erro.
- A API tem documentação acessível por Swagger/OpenAPI.
- O README explica como configurar e executar o projeto.
- O repositório contém testes automatizados relevantes.

## Diretrizes e checklist do repositório

- Começar com uma aplicação organizada em camadas e permitir que a estrutura cresça conforme a necessidade.
- Não introduzir microsserviços, CQRS ou MediatR no início; priorizar domínio de HTTP, C#, orientação a objetos, SQL, Angular, injeção de dependência e validações.
- Documentar objetivo, funcionalidades, tecnologias, pré-requisitos e execução no README.
- Incluir imagens dos principais fluxos, descrição da arquitetura e responsabilidades das camadas.
- Documentar o banco por script SQL ou migrations e explicar os relacionamentos.
- Documentar endpoints, parâmetros e exemplos de uso.
- Cobrir com testes unitários as principais regras de negócio.
- Manter commits pequenos, claros e compreensíveis.

## Decisões ainda em aberto

Detalhes não especificados acima — por exemplo, campos exatos da tarefa, regras de exclusão, filtros disponíveis, formato de paginação e conteúdo detalhado do painel — serão definidos antes ou durante a etapa correspondente, sem presumir requisitos adicionais.
