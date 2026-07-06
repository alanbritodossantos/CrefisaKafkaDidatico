# Roteiro de aula

## Aula 1: enxergar o fluxo

1. Rode `docker compose up -d`.
2. Abra o Angular em http://localhost:4200.
3. Envie uma solicitacao.
4. Abra o Swagger em http://localhost:5088/swagger.
5. Abra o Kafka UI em http://localhost:8080.
6. Encontre o topico `crefisa.loan-requests`.

Pergunta para responder:

> Quem publicou a mensagem e quem consumiu?

## Aula 2: idempotencia

1. Envie uma solicitacao.
2. Copie a mesma `Idempotency-Key`.
3. Envie novamente sem mudar o corpo.
4. Veja que a API devolve a resposta salva.
5. Mude o valor solicitado e envie com a mesma chave.
6. Veja o erro `409 Conflict`.

Pergunta para responder:

> Por que a API nao aceitou a mesma chave com outro corpo?

## Aula 3: Kafka como fila duravel

1. Pare o Worker.
2. Envie uma solicitacao pelo Angular.
3. Veja que a API responde mesmo sem o Worker.
4. Abra o Kafka UI e veja a mensagem no topico.
5. Ligue o Worker.
6. Atualize o Angular e veja o status final.

Pergunta para responder:

> O que aconteceu com a mensagem enquanto o Worker estava parado?

## Aula 4: Clean Architecture

1. Abra `src/backend/CrefisaKafka.Domain`.
2. Confirme que nao existe referencia a Kafka, EF Core ou ASP.NET.
3. Abra `src/backend/CrefisaKafka.Application`.
4. Veja as interfaces.
5. Abra `src/backend/CrefisaKafka.Infrastructure`.
6. Veja as implementacoes reais.

Pergunta para responder:

> Por que a regra de negocio fica mais facil de testar assim?
