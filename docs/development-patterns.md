# TaskFlow — padrões e exemplos de desenvolvimento

Este guia é uma referência didática para implementar futuras funcionalidades nas camadas .NET e Angular. A pasta `Examples` fica dentro da pasta funcional de cada camada: por exemplo, `Controllers/Examples`, `Entities/Examples`, `Services/Examples` e `Repositories/Examples`. No Angular, os samples ficam dentro de `models/examples`, `services/examples` ou `components/examples`. Eles não são uma especificação aprovada de domínio nem uma feature conectada: o controller está excluído da descoberta MVC, o contexto EF não está registrado e a amostra Angular não está em uma rota. Campos, validações, endpoints, persistência e UX definitivos devem ser confirmados quando a funcionalidade correspondente for planejada.

O exemplo não implementa status de tarefa. Não o conecte à inicialização da aplicação nem trate suas validações como regras aprovadas para a feature real.

## Regras gerais

- Mantenha a solução em camadas simples; não introduza CQRS, MediatR ou microsserviços sem uma necessidade concreta.
- Faça dependências apontarem para dentro: `Domain` não depende das outras camadas; `Application` depende de `Domain`; `Infrastructure` implementa contratos da `Application`; `Api` compõe as dependências.
- Mantenha uma única classe, interface, enum ou record público por arquivo, com o nome do arquivo correspondente ao tipo.
- Controllers traduzem HTTP para chamadas de aplicação. Não devem conter regras de negócio nem consultas EF Core.
- Use DTOs próprios para entrada e saída da API. Não exponha entidades do domínio diretamente no contrato HTTP.
- Valide entradas na fronteira da API e proteja invariantes do domínio na própria entidade/regra de domínio.
- Mantenha componentes Angular focados em apresentação e interação; concentre HTTP em services e use Reactive Forms para formulários.
- Cubra regras relevantes com testes pequenos e determinísticos. Não teste detalhes internos sem valor comportamental.
- Os exemplos de nomes e assinaturas abaixo são ilustrativos; ajuste-os aos requisitos aprovados e às convenções consolidadas no código.

## Fluxo e localização dos arquivos

```text
src/TaskFlow.Domain/
  Entities/Examples/TaskSample.cs
  Entities/Examples/CategorySample.cs
  Entities/TaskItem.cs
  Enums/TaskState.cs
  Enums/TaskPriority.cs
src/TaskFlow.Application/
  DTOs/Examples/
  Interfaces/Examples/
  Services/Examples/
  DTOs/Tasks/
  Interfaces/ITaskRepository.cs
  Services/TaskService.cs
src/TaskFlow.Infrastructure/
  Data/Examples/
  Data/TaskFlowDbContext.cs
  Data/Configurations/TaskItemConfiguration.cs
  Repositories/Examples/
  Repositories/TaskRepository.cs
src/TaskFlow.Api/
  Controllers/TasksController.cs
  Controllers/Examples/TaskSamplesController.cs
  Configurations/DependencyInjection.cs
tests/TaskFlow.Tests/
  Domain/
  Application/
  Infrastructure/
frontend/taskflow-web/src/app/
  features/tasks/
    models/examples/
    models/
    services/examples/
    services/
    components/examples/
    pages/
    components/
frontend/taskflow-web/tests/app/features/tasks/
  services/examples/
  pages/
  components/
```

Uma feature costuma atravessar as camadas nesta direção:

```text
Angular page/form → Angular service → HTTP API → controller
  → Application service → Application repository contract
  → Infrastructure repository / EF Core → SQL Server
```

## 1. Domain — modelo e regras

Entidades representam conceitos do domínio; enums representam conjuntos fechados de opções. Regras que devem permanecer válidas independentemente da API ou do banco pertencem ao domínio.

Exemplo simplificado:

```csharp
namespace TaskFlow.Domain.Enums;

public enum TaskState
{
    Pending,
    InProgress,
    Completed
}

public enum TaskPriority
{
    Low,
    Medium,
    High
}
```

```csharp
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public sealed class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public TaskState Status { get; private set; }
    public TaskPriority Priority { get; private set; }

    private TaskItem() { }

    public TaskItem(Guid id, string title, TaskPriority priority)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("An identifier is required.", nameof(id));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("A title is required.", nameof(title));

        Id = id;
        Title = title.Trim();
        Priority = priority;
        Status = TaskState.Pending;
    }

    public void ChangeStatus(TaskState status) => Status = status;
}
```

As validações e o estado inicial acima servem apenas para demonstrar encapsulamento; confirme essas regras antes de adotá-las. Não inclua na entidade detalhes de HTTP, EF Core ou Angular.

## 2. Application — contratos e caso de uso

Application coordena o caso de uso e define portas necessárias. DTOs fazem parte do contrato da aplicação/API, não são entidades do domínio.

```csharp
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(TaskItem task, CancellationToken cancellationToken);
}
```

```csharp
namespace TaskFlow.Application.DTOs.Tasks;

public sealed record CreateTaskRequest(string Title, string Priority);
public sealed record TaskResponse(Guid Id, string Title, string Status, string Priority);
```

Um serviço de aplicação recebe os contratos pelo construtor, coordena a operação e retorna um resultado explícito:

```csharp
using TaskFlow.Application.DTOs.Tasks;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Services;

public sealed class TaskService(ITaskRepository repository)
{
    public async Task<TaskResponse> CreateAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<TaskPriority>(request.Priority, ignoreCase: true, out var priority))
            throw new ArgumentException("Priority is invalid.", nameof(request));

        var task = new TaskItem(Guid.NewGuid(), request.Title, priority);
        await repository.AddAsync(task, cancellationToken);

        return new TaskResponse(task.Id, task.Title, task.Status.ToString(), task.Priority.ToString());
    }
}
```

Esta assinatura também é um exemplo: a política definitiva para erros e resultados deve ser consistente em toda a aplicação. Evite duplicar regras de domínio no serviço.

## 3. Infrastructure — persistência e mapeamento

Infrastructure implementa os contratos da Application. Configure o mapeamento do banco em `IEntityTypeConfiguration<T>` à medida que o modelo real for decidido; mantenha connection strings fora do código.

```csharp
using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Data;

public sealed class TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options)
    : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
```

```csharp
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories;

public sealed class TaskRepository(TaskFlowDbContext dbContext) : ITaskRepository
{
    public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Tasks.SingleOrDefaultAsync(task => task.Id == id, cancellationToken);

    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken)
    {
        await dbContext.Tasks.AddAsync(task, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
```

Ao definir o esquema efetivo, adicione configuração explícita de tabelas, colunas, relacionamentos, índices e migrations. Evite iniciar o banco ou semear dados silenciosamente durante a inicialização da API.

## 4. API — controller e composição

Controllers definem rotas e códigos HTTP; delegam o trabalho para Application. Use `CreatedAtAction` ao criar um recurso que possa ser consultado por rota própria.

```csharp
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs.Tasks;
using TaskFlow.Application.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController(TaskService taskService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TaskResponse>> Create(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var response = await taskService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TaskResponse> GetById(Guid id) =>
        NotFound(); // Exemplo de contrato; conectar ao caso de uso ao implementar a feature.
}
```

O método `GetById` acima é deliberadamente um placeholder documental, não deve ser copiado como endpoint final. Registre serviços, repositórios e `DbContext` na composição da aplicação, preferencialmente em métodos de extensão por camada, sem colocar lógica de negócio no `Program.cs`.

## 5. Testes .NET — comportamento

Separe testes por camada e nomeie pelo comportamento observado. Domain pode ser testado sem banco; Application deve usar um repositório substituto; testes de Infrastructure verificam mapeamentos e persistência com uma estratégia de teste adequada.

```csharp
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Tests.Domain;

public sealed class TaskItemTests
{
    [Fact]
    public void Constructor_starts_task_as_pending()
    {
        var task = new TaskItem(Guid.NewGuid(), "Review API contract", TaskPriority.Medium);

        Assert.Equal(TaskState.Pending, task.Status);
    }
}
```

Este teste documenta somente o exemplo de entidade acima. Quando as regras reais forem acordadas, escreva testes para os comportamentos e limites dessas regras, não para repetir os nomes das propriedades.

## 6. Angular — modelo, HTTP e formulário

O modelo TypeScript expressa o contrato consumido pelo front-end. Mantenha-o alinhado com os DTOs da API, sem importar tipos C# ou expor tipos de persistência.

```typescript
export type TaskState = 'Pending' | 'InProgress' | 'Completed';
export type TaskPriority = 'Low' | 'Medium' | 'High';

export interface Task {
  id: string;
  title: string;
  status: TaskState;
  priority: TaskPriority;
}

export interface CreateTaskRequest {
  title: string;
  priority: TaskPriority;
}
```

Service concentra HTTP e usa `HttpClient`; componentes não devem construir URLs nem chamar `fetch` diretamente.

```typescript
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateTaskRequest, Task } from '../models/task';

@Injectable({ providedIn: 'root' })
export class TasksService {
  private readonly http = inject(HttpClient);
  private readonly endpoint = '/api/tasks';

  create(request: CreateTaskRequest): Observable<Task> {
    return this.http.post<Task>(this.endpoint, request);
  }
}
```

Um formulário deve declarar campos e validações com Reactive Forms. A tela trata loading, sucesso e erros do serviço; não considere uma resposta de sucesso antes de a chamada terminar.

```typescript
import { FormControl, FormGroup, Validators } from '@angular/forms';

readonly form = new FormGroup({
  title: new FormControl('', {
    nonNullable: true,
    validators: [Validators.required],
  }),
  priority: new FormControl<'Low' | 'Medium' | 'High'>('Medium', {
    nonNullable: true,
  }),
});
```

O campo inicial e suas validações são ilustrativos. Reactive Forms deve ser a escolha padrão para formulários da feature; extraia componentes reutilizáveis somente quando houver reutilização ou ganho claro.

## 7. Testes Angular — pasta dedicada

Todos os arquivos `*.spec.ts` ficam sob `frontend/taskflow-web/tests/`, espelhando os caminhos de `src/app`. Por exemplo:

```text
src/app/features/tasks/services/tasks.service.ts
tests/app/features/tasks/services/tasks.service.spec.ts
```

Teste componentes pelo comportamento visível e services com `HttpTestingController`, verificando método, URL, payload e resposta. Não coloque specs ao lado dos arquivos de produção.

```typescript
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { afterEach, TestBed } from '@angular/core/testing';
import { TasksService } from '../../../../../src/app/features/tasks/services/tasks.service';

describe('TasksService', () => {
  let service: TasksService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(TasksService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('posts a task to the API', () => {
    service.create({ title: 'Review API contract', priority: 'Medium' }).subscribe();

    const request = http.expectOne('/api/tasks');
    expect(request.request.method).toBe('POST');
    request.flush({
      id: '00000000-0000-0000-0000-000000000001',
      title: 'Review API contract',
      status: 'Pending',
      priority: 'Medium',
    });
  });
});
```

## Antes de promover um exemplo a feature real

1. Confirme campos, regras de validação, transições de estado, exclusão e comportamento de categoria.
2. Aprove os contratos REST e os formatos de paginação/filtro quando forem necessários.
3. Atualize os DTOs, modelos TypeScript, persistência e testes em conjunto.
4. Configure a conexão SQL Server e migrations sem incluir credenciais no repositório.
5. Remova placeholders e valide build, testes e endpoints reais antes de considerar a etapa concluída.
