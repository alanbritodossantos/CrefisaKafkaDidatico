# Kafka explicado

## O que e Kafka?

Kafka e como um mural de recados muito organizado.

Uma pessoa cola um recado no mural. Outra pessoa passa depois, le o recado e faz uma tarefa. O ponto importante: quem escreveu nao precisa esperar quem vai ler.

No projeto:

- A API escreve o recado.
- O Kafka guarda o recado no topico `crefisa.loan-requests`.
- O Worker le o recado e processa a solicitacao.

## Palavras importantes

**Producer**: quem publica mensagens. Neste projeto, o `OutboxPublisherHostedService` e o producer.

**Topic**: uma gaveta ou mural especifico. Aqui usamos `crefisa.loan-requests`.

**Consumer**: quem le mensagens. Neste projeto, o `LoanRequestKafkaConsumerHostedService` e o consumer.

**Consumer group**: grupo de consumidores que divide o trabalho. Aqui o grupo e `crefisa-credit-analysis-worker`.

**Offset**: a posicao da mensagem no topico. E como marcar a pagina do livro para saber ate onde voce leu.

## Por que nao chamar tudo direto?

Sem Kafka:

```text
Angular -> API -> processa tudo na hora
```

Com Kafka:

```text
Angular -> API -> Kafka -> Worker
```

Isso ajuda quando:

- o processamento demora;
- muitos pedidos chegam ao mesmo tempo;
- voce quer tentar de novo se algo falhar;
- varios sistemas precisam reagir ao mesmo evento.

## O que ver na pratica

1. Abra o Kafka UI em http://localhost:8080.
2. Envie uma solicitacao pelo Angular.
3. Veja o topico `crefisa.loan-requests`.
4. Veja a mensagem JSON publicada.
5. Rode o Worker e observe o status mudar no Angular.
