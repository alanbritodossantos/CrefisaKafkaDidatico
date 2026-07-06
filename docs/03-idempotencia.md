# Idempotencia

Idempotencia significa: fazer a mesma coisa duas vezes deve dar o mesmo resultado, sem duplicar o efeito.

Exemplo simples: se voce aperta "enviar" duas vezes sem querer, nao deve nascer duas solicitacoes de credito iguais.

## Onde este projeto usa idempotencia

### 1. HTTP

O Angular envia o header:

```http
Idempotency-Key: aula-kafka-001
```

A API salva essa chave na tabela `IdempotencyRecords`.

Se a mesma chave voltar com o mesmo corpo:

- a API devolve a resposta salva;
- nao cria nova solicitacao;
- nao grava novo evento de outbox.

Se a mesma chave voltar com outro corpo:

- a API retorna `409 Conflict`;
- isso evita misturar duas operacoes diferentes com a mesma chave.

### 2. Producer Kafka

O producer usa:

```csharp
EnableIdempotence = true
Acks = Acks.All
```

Isso reduz risco de mensagem duplicada quando o producer precisa tentar envio novamente.

### 3. Consumer Kafka

O Worker salva o `MessageId` em `ProcessedMessages`.

Se a mesma mensagem chegar de novo:

- o Worker percebe que ja processou;
- confirma o offset;
- nao decide o mesmo pedido duas vezes.

## Por que isso importa?

Sistemas reais falham de jeitos comuns:

- usuario clica duas vezes;
- navegador repete a chamada;
- API cai depois de gravar no banco;
- Kafka entrega a mensagem outra vez;
- Worker cai antes de confirmar o offset.

Idempotencia deixa esses problemas menos perigosos.
