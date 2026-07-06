# Fluxo da funcionalidade

```mermaid
sequenceDiagram
    participant A as Angular
    participant API as API .NET 8
    participant DB as SQL Server
    participant K as Kafka
    participant W as Worker

    A->>API: POST /api/loan-requests + Idempotency-Key
    API->>DB: Verifica chave idempotente
    alt chave ja existe
        DB-->>API: Resposta salva
        API-->>A: 200 OK sem criar novo pedido
    else chave nova
        API->>DB: Salva solicitacao + resposta + outbox
        API-->>A: 201 Created
        API->>DB: Outbox publisher busca mensagem pendente
        API->>K: Publica LoanRequestCreatedIntegrationEvent
        W->>K: Consome mensagem
        W->>DB: Verifica MessageId em ProcessedMessages
        W->>DB: Atualiza status para Approved ou Rejected
    end
```

## O que cada parte faz

**Angular**

Mostra o formulario, envia a solicitacao e lista o status.

**API**

Recebe o pedido, valida os dados, aplica idempotencia HTTP e grava no banco.

**Outbox**

Evita perder evento. A API salva primeiro no SQL Server e depois um servico publica no Kafka.

**Kafka**

Guarda o evento ate o Worker consumir.

**Worker**

Le o evento e aplica uma regra didatica:

- aprova se a parcela cabe em ate 30% da renda;
- reprova se a parcela passa de 30% da renda;
- reprova se o valor total passa de 10 vezes a renda.
