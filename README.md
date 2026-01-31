# 🚀 Local RAG: Enterprise Private AI Knowledge Base

> **Architected for Resume**: A Modular Monolith demonstration using .NET 10, Semantic Kernel, and PostgreSQL (pgvector).

## 📖 Overview

This project aims to build an **enterprise-grade private RAG (Retrieval-Augmented Generation) system**.
The core objective is to address enterprise data privacy concerns through local LLM development (Ollama) while maintaining architectural flexibility to seamlessly switch to cloud models (Azure OpenAI).

### Core Values

* **Privacy First:** Data stays local, fully on-premises operation.
* **Clean Architecture:** Strict adherence to Separation of Concerns.
* **Modular Monolith:** Modular monolithic architecture balancing development speed and maintainability.
* **Abstraction:** AI service abstraction via Semantic Kernel, supporting multiple LLM backends.

## 🛠️ Tech Stack

| Category | Technology | Description |
| --- | --- | --- |
| **Framework** | .NET 10 | Web API, Minimal API |
| **Architecture** | Clean Architecture | Domain, Application, Infrastructure, API |
| **AI Orchestration** | Microsoft Semantic Kernel | AI flow management, Prompt Engineering |
| **Vector Database** | PostgreSQL + pgvector | Vector storage & similarity search |
| **ORM** | EF Core 10 | Code-First, Vector Type mapping |
| **LLM (Local)** | Ollama | `llama3.2:1b` (Chat), `nomic-embed-text` (Embedding) |
| **LLM (Prod)** | Azure OpenAI | Ready to switch via configuration |

---

## 📅 Development Roadmap

### Phase 1: Infrastructure & Core Architecture

* [x] **Week 1: Project Initialization**
* [x] Establish Clean Architecture solution structure (Domain/App/Infra/API).
* [x] Configure Docker Compose (PostgreSQL + Ollama).
* [x] Implement Dependency Injection (DI) container configuration.


* [x] **Week 2: Core Engine & Vector DB**
* [x] Configure Semantic Kernel to connect with local Ollama.
* [x] Implement OpenAI Connector (Chat + Embedding).
* [x] Configure EF Core with pgvector extension (`vector(768)`).
* [x] Verify Embedding generation API.



### Phase 2: Data Processing Pipeline (Ingestion Pipeline)

* [ ] **Week 3: Knowledge Ingestion (Write Flow)** 👈 **Current Focus**
* [ ] Define document upload API (File Upload).
* [ ] Implement text chunking strategy (Text Chunking Strategy).
* [ ] Build Embedding generation pipeline.
* [ ] Implement database storage (Upsert Logic).



### Phase 3: Retrieval & Generation

* [ ] **Week 4: RAG Implementation (Read Flow)**
* [ ] Implement vector similarity search (Cosine Similarity Search).
* [ ] Design Prompt Template (System Prompt + Context Injection).
* [ ] Integrate Semantic Kernel Plugin to execute RAG flow.
* [ ] Optimize `Temperature` and `TopP` parameters for better responses.



### Phase 4: Optimization & Productization

* [ ] **Week 5: Advanced Features & UI**
* [ ] Implement conversation history (Chat History).
* [ ] Optimize search algorithm (Hybrid Search: Vector + Full Text).
* [ ] Build simple Web UI (Blazor or React) or enhance Swagger.


* [ ] **Week 6: Cloud Readiness**
* [ ] Implement Azure OpenAI configuration switching.
* [ ] Docker Compose production environment setup.
* [ ] Performance stress testing.



---

## ⚡ Quick Start

### 1. Prerequisites

* [Docker Desktop](https://www.docker.com/products/docker-desktop/)
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
* Postman or Curl

### 2. Start Infrastructure Services

```bash
docker-compose up -d

```

### 3. Prepare AI Models (Ollama)

Enter Ollama container and download required models:

```bash
docker exec -it localrag-ollama ollama pull llama3.2:1b
docker exec -it localrag-ollama ollama pull nomic-embed-text

```

### 4. Database Migration

Ensure database schema is created:

```bash
dotnet ef database update -p src/LocalRAG.Infrastructure -s src/LocalRAG.API

```

### 5. Run the Project

```bash
dotnet run --project src/LocalRAG.API

```

---

## 📐 Architecture Diagram

```mermaid
graph TD
    User[Client / UI] --> API[Web API Layer]
    
    subgraph "Core Logic"
        API --> App[Application Layer]
        App --> Domain[Domain Layer]
    end
    
    subgraph "Infrastructure Layer"
        App --> Infra[Infrastructure]
        Infra --> SK[Semantic Kernel]
        Infra --> EF[EF Core Context]
    end
    
    subgraph "External Services (Docker)"
        SK --> Ollama[Ollama LLM]
        EF --> PG[PostgreSQL + pgvector]
    end

```

---

### 📝 Development Notes

* **Embedding Model:** Using `nomic-embed-text`, dimension fixed at `768`.
* **Vector Type:** PGVector uses `vector` type, mapped to `Vector` class in EF Core.
* **SK Connection:** Uses `OpenAITextEmbeddingGenerationService` direct injection to bypass Extension Method version compatibility issues.

---

**Current Status:** Ready for Week 3 (Ingestion Pipeline).