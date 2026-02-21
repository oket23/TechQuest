# TechQuest

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![Docker](https://img.shields.io/badge/Docker-Enabled-2496ED?style=flat-square&logo=docker)
![Architecture](https://img.shields.io/badge/Architecture-Microservices-orange?style=flat-square)
![RabbitMQ](https://img.shields.io/badge/Messaging-RabbitMQ-FF6600?style=flat-square&logo=rabbitmq)
![gRPC](https://img.shields.io/badge/RPC-gRPC-244c5a?style=flat-square&logo=grpc)

A distributed transaction orchestration demonstration built on **.NET 10** using the **Orchestrator Pattern**. The project showcases hybrid inter-service communication — **asynchronous messaging** via RabbitMQ (MassTransit) combined with **synchronous RPC** via gRPC — all running in a fully containerized Docker environment.

---

## 💡 Why This Project Matters

This project demonstrates how to design and implement real-world distributed transactions rather than simple CRUD applications. It highlights:

- **Orchestrator Pattern:** A single coordinator (`ServiceA`) manages the entire transaction flow, dispatching work and aggregating results from multiple services.
- **Hybrid Communication:** Seamlessly combines async messaging (MassTransit/RabbitMQ) for parallel processing with synchronous gRPC for the final transactional commit.
- **Parallel Async Execution:** Uses `Task.WhenAll` to call `ServiceA` and `ServiceB` concurrently, minimizing total transaction latency.
- **Resilient Cancellation:** Linked `CancellationTokenSource` ensures that if one parallel task fails, all other in-flight tasks are immediately cancelled — preventing resource leaks.
- **Infrastructure as Code:** Fully containerized environment with `service_healthy` startup conditions ensuring RabbitMQ is ready before services connect.
- **Structured Logging:** Context-enriched logging via **Serilog** traces the `TransactionId` across all service boundaries.

---

## 🏗 System Architecture

The system uses the **Orchestrator Pattern** where `ServiceA` acts as the central coordinator — it dispatches work, waits for results, and makes the final commit decision.

```mermaid
graph TD
  classDef bigText font-size:18px;

  subgraph Internal Network [Docker Network: techquest-network]
    style Internal Network stroke:#333,stroke-width:2px

    Client[HTTP Client] -->|POST /run| ServiceA[⚙️ Service A<br/>Orchestrator]
    
    ServiceA -->|Req/Res| Bus{🐰 RabbitMQ}
    
    Bus -->|Consume| WorkerA[🛠️ Service A Consumer]
    Bus -->|Consume| WorkerB[🛠️ Service B Consumer]
    
    ServiceA -->|Wait for All| Sync((Sync))
    WorkerA -.->|Return Result| Sync
    WorkerB -.->|Return Result| Sync
    
    Sync -->|gRPC Commit| ServiceC[🛡️ Service C<br/>gRPC Server]
    
    class Client,ServiceA,Bus,WorkerA,WorkerB,ServiceC,Sync bigText
  end

```

### 🧩 Transaction Flow

1. **Trigger:** Client sends `POST /api/v1/transaction/run` to `ServiceA`.
2. **Parallel Dispatch:** `ServiceA` generates a unique `TransactionId` and sends two **parallel** requests via RabbitMQ using MassTransit's `IRequestClient`.
3. **Async Processing:** Consumers in `ServiceA` and `ServiceB` process their messages and respond with boolean success flags.
4. **Synchronization:** The orchestrator awaits both results with `Task.WhenAll`. If either task fails, the linked `CancellationToken` cancels all remaining work immediately.
5. **Final Commit:** Results are forwarded to `ServiceC` via a synchronous **gRPC** call for the final transaction commit.
6. **Response:** `ServiceA` returns the final result to the client.

---

## 🛠 Tech Stack

| Category | Technology | Usage |
| --- | --- | --- |
| **Framework** | **.NET 10** | High-performance backend with Minimal APIs |
| **Async Messaging** | **MassTransit + RabbitMQ** | Request/Response pattern over message broker |
| **Sync RPC** | **gRPC (Protobuf)** | Low-latency synchronous transaction commit |
| **Logging** | **Serilog** | Structured console logging with context enrichment |
| **Containerization** | **Docker + Compose** | Isolated service environments with health checks |

---

## 🚀 Getting Started

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 1. Environment Setup

Create a `.env` file in the root directory using `.env.example` as a template:

```ini
RABBITMQ_USER=guest
RABBITMQ_PASSWORD=guest
RABBITMQ_PORT=5672
RABBITMQ_MGMT_PORT=15672
```

### 2. Run with Docker

```bash
docker compose up --build
```

> ServiceA and ServiceB will wait for RabbitMQ to report a healthy state before starting.

### 3. Trigger a Transaction

Via Swagger UI at `http://localhost:5000/swagger` or curl:

```bash
curl -X POST http://localhost:5000/api/v1/transaction/run
```

Expected response:
```json
{
  "success": true
}
```

### 4. Monitoring

- **RabbitMQ Management UI:** `http://localhost:15672` (Login: `guest` / `guest`) — inspect queues, exchanges, and message rates.
- **Docker Logs:** `docker compose logs -f` — trace the `TransactionId` across all three services in real time.

### 5. Stop the Services

```bash
docker compose down
```

---

## 📂 Project Structure

```text
src/
├── ServiceA/                 # Orchestrator: REST API + MassTransit Publisher + gRPC Client
│   ├── Consumers/            # ServiceAConsumer (self-request via RabbitMQ)
│   ├── Endpoints/            # Minimal API endpoint definitions
│   ├── Interfaces/           # ITransactionOrchestrator, IMassTransitService, IGrpcService
│   └── Services/             # TransactionOrchestrator, MassTransitService, GrpcService
├── ServiceB/                 # Worker Service: MassTransit Consumer only
│   └── Consumers/            # ServiceBConsumer
├── ServiceC/                 # gRPC Server: final transaction commit
│   └── Services/             # TransactionGrpcService
└── Shared/                   # Shared contracts and proto definitions
    ├── Contracts/            # MassTransit message records (Request/Response)
    └── Protos/               # transaction.proto (gRPC service definition)
```

---

## ⚖️ Design Decisions

**Why Request/Response over Publish/Subscribe?**
The orchestrator needs to wait for results from both services before proceeding. MassTransit's `IRequestClient` enables this over RabbitMQ without tight coupling between services. Pure Pub/Sub would require a full Saga State Machine — over-engineering for this use case.

**Why gRPC for ServiceC?**
The final commit requires an immediate, guaranteed synchronous response. gRPC over HTTP/2 with binary Protobuf serialization provides lower latency and stronger typing compared to REST, making it the right fit for this step.

**Why `Task.WhenAll` with LinkedCancellationToken?**
Parallel execution reduces total latency compared to sequential awaits. The linked `CancellationTokenSource` ensures that if one task fails, the other is immediately cancelled rather than continuing to consume broker and network resources.

