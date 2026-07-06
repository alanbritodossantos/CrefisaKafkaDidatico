# Crefisa Kafka Didatico

Projeto didatico para entender Kafka usando uma funcionalidade simples de credito: um cliente envia uma solicitacao, a API salva com idempotencia, um evento vai para o Kafka e um Worker decide se a solicitacao foi aprovada ou reprovada.

Este projeto nao e oficial da Crefisa. Ele usa o nome apenas como cenario de estudo.

## Ideia em linguagem simples

Imagine uma escola com um mural de recados.

- O Angular e a aluna que escreve o pedido.
- A API .NET 8 e a secretaria que confere se o pedido ja foi entregue antes.
- O SQL Server e o caderno onde a secretaria registra tudo.
- O Kafka e o mural: ele segura os recados em ordem dentro de um topico.
- O Worker e a pessoa responsavel por ler o mural e resolver cada recado.

Se a aluna apertar o botao duas vezes com a mesma `Idempotency-Key`, a secretaria responde: "ja recebi esse pedido", e nao cria outro.

## Stack

- Angular para exibicao.
- .NET 8 Web API.
- .NET 8 Worker Service.
- Kafka como ponto principal de comunicacao assicrona.
- SQL Server para persistencia.
- Idempotencia no HTTP, no producer Kafka e no consumer.
- Clean Architecture e SOLID.

## Estrutura

```text
src/
  backend/
    CrefisaKafka.Domain/          regra de negocio pura
    CrefisaKafka.Application/     casos de uso e interfaces
    CrefisaKafka.Infrastructure/  EF Core, SQL Server, Kafka, Outbox
    CrefisaKafka.Api/             controllers HTTP
    CrefisaKafka.Worker/          consumidor Kafka
  frontend/
    crefisa-kafka-web/            Angular
tests/
  CrefisaKafka.UnitTests/
docs/
```

## Como rodar

Pre-requisitos:

- Docker Desktop.
- .NET SDK 8.
- Node.js e npm.

Suba Kafka, Kafka UI e SQL Server:

```powershell
docker compose up -d
```

Rode a API:

```powershell
dotnet run --project src/backend/CrefisaKafka.Api/CrefisaKafka.Api.csproj --launch-profile http
```

Rode o Worker em outro terminal:

```powershell
dotnet run --project src/backend/CrefisaKafka.Worker/CrefisaKafka.Worker.csproj
```

Rode o Angular:

```powershell
cd src/frontend/crefisa-kafka-web
npm install
npm start
```

URLs:

- Frontend: http://localhost:4200
- API Swagger: http://localhost:5088/swagger
- Kafka UI: http://localhost:8080

## Fluxo principal

1. Angular faz `POST /api/loan-requests` com header `Idempotency-Key`.
2. API valida o pedido.
3. API grava a solicitacao, a resposta idempotente e uma mensagem de outbox no SQL Server.
4. Outbox publisher le a mensagem pendente e publica no topico Kafka `crefisa.loan-requests`.
5. Worker consome o topico.
6. Worker verifica se o `MessageId` ja foi processado.
7. Worker aplica uma regra simples de credito e atualiza o status no SQL Server.
8. Angular lista as solicitacoes e mostra o status final.

## Endpoints principais

Criar solicitacao:

```http
POST http://localhost:5088/api/loan-requests
Content-Type: application/json
Idempotency-Key: aula-kafka-001

{
  "customerName": "Ana Souza",
  "document": "12345678901",
  "monthlyIncome": 2500,
  "requestedAmount": 8000,
  "installments": 24
}
```

Listar:

```http
GET http://localhost:5088/api/loan-requests
```

Health check:

```http
GET http://localhost:5088/api/health
```

## Validacao local

```powershell
dotnet restore CrefisaKafkaDidatico.sln
dotnet build CrefisaKafkaDidatico.sln --no-restore
dotnet test CrefisaKafkaDidatico.sln --no-build

cd src/frontend/crefisa-kafka-web
npm install
npm run build
```

## Documentacao

- [Kafka explicado](docs/01-kafka-explicado.md)
- [Fluxo da funcionalidade](docs/02-fluxo-da-funcionalidade.md)
- [Idempotencia](docs/03-idempotencia.md)
- [Clean Architecture e SOLID](docs/04-clean-architecture-solid.md)
- [Roteiro de aula](docs/05-roteiro-de-aula.md)
- [GitHub e commits](docs/06-github.md)
