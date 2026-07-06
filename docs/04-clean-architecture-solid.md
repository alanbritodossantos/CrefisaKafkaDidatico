# Clean Architecture e SOLID

## Dependencias

```mermaid
flowchart LR
    API[API .NET 8] --> Application
    Worker[Worker] --> Application
    API --> Infrastructure
    Worker --> Infrastructure
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
```

Regra principal:

O `Domain` nao depende de nada externo. Ele nao sabe que existe Angular, API, Kafka, SQL Server ou EF Core.

## Camadas

**Domain**

Contem `LoanRequest`, `LoanRequestStatus` e `LoanDecision`.

**Application**

Contem casos de uso:

- `LoanRequestAppService`
- `LoanRequestProcessingService`
- interfaces como `ILoanRequestRepository`, `IOutbox`, `IIdempotencyStore`

**Infrastructure**

Implementa detalhes externos:

- EF Core
- SQL Server
- Kafka producer
- Kafka consumer
- Outbox

**Api**

Expõe HTTP.

**Worker**

Sobe o consumidor Kafka.

## SOLID no projeto

**S - Single Responsibility**

Cada classe tem uma responsabilidade clara. Exemplo: `SimpleLoanDecisionPolicy` decide credito; `OutboxPublisherHostedService` publica eventos.

**O - Open/Closed**

Para trocar a regra de decisao, crie outra implementacao de `ILoanDecisionPolicy` sem mudar o Worker.

**L - Liskov Substitution**

As implementacoes podem ser usadas onde as interfaces sao esperadas.

**I - Interface Segregation**

As interfaces sao pequenas. Exemplo: `IOutbox` so adiciona eventos; nao mistura consulta, Kafka e banco.

**D - Dependency Inversion**

A aplicacao depende de interfaces. A infraestrutura fornece as implementacoes.
