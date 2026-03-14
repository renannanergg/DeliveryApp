# DeliveryApp 

Este repositório contém o ecossistema central do DeliveryApp, composto por uma Web API de alto desempenho e um Background Worker para processamento assíncrono. A solução foi desenhada utilizando Clean Architecture e padrões distribuídos para garantir que o sistema suporte o crescimento da operação.


## 🏗️ Arquitetura e Design
O projeto utiliza **Clean Architecture** como base, complementada por padrões de design avançados:

* **DDD (Domain-Driven Design):** O core do negócio é o centro da solução. Utilizamos estratégias de *Bounded Contexts*, *Entities*, *Value Objects* e *Domain Events* para manter a lógica de negócio isolada de detalhes de infraestrutura.
* **CQRS (Command Query Responsibility Segregation):** A separação entre **Commands** (criação, atualização e deleção) e **Queries** (leitura e relatórios) permite otimizar cada operação.
    * **Writes:** Utilizam Entity Framework Core para garantir consistência e integridade nas transações transacionais no SQL Server.
     * **Reads:** Utilizam Dapper para consultas de ultra-performance, evitando o *overhead* do ORM em leituras complexas.
     * **Unit of Work (UoW):** Implementado para garantir a consistência das transações. Ao orquestrar múltiplos repositórios, o UoW assegura que todas as alterações sejam persistidas (Commit) ou descartadas (Rollback) de forma atômica no SQL Server.
* **API:** Camada de apresentação e contratos (Controllers).
* **Application:** Casos de uso e lógica de orquestração.
* **Domain:** Entidades de negócio, interfaces e regras principais.
* **Infrastructure:** Implementação técnica, acesso a dados e mensageria.
    *    **Repository Pattern:** Abstrai a persistência, permitindo que as camadas superiores (Application/Domain) acessem entidades através de interfaces (ex: `IRestaurantRepository`). Isso facilita a escrita de testes unitários com mocks.
* **IoC:** Configuração de Injeção de Dependência (Dependency Injection).


## 🔗 Fluxo Orientado a Eventos
Esta API atua como **Producer**. Ao persistir um comando (ex: `CreateOrderCommand`), o sistema dispara **Domain Events** que, após o commit, publicam mensagens no Apache Kafka. Isso desacopla totalmente a lógica de entrega das notificações, permitindo que o `DeliveryAppNotifier` (Worker) escale de forma independente. o DeliveryAppNotifier) processem notificações de forma assíncrona e desacoplada.


## 🚀 Tecnologias e Ferramentas
* **Framework:** .NET 9
* **DDD & CQRS:** Implementação de **MediatR** para orquestração de comandos.
* **ORM (SQL Server):** Entity Framework Core para (Commands/Migrations) & Dapper (Queries).
* **NoSQL:** MongoDB Driver (para persistência de documentos de pedidos).
* **Mensageria:** Confluent.Kafka (para publicação de eventos).
* **Mapeamento:** AutoMapper
* **Infraestrutura:** Docker & Docker Compose.

## 🛠️ Configuração de Ambiente

1. **Infraestrutura:** Suba os serviços de suporte (Kafka, SQL Server, MongoDB) utilizando o `docker-compose` contido na pasta `/Docker`:
   ```bash
   docker-compose up -d

2. **Migrations**: O projeto utiliza EF Core para gerenciar o esquema do SQL Server:
	 ```bash
	dotnet ef database update --project src/DeliveryApp.Infrastructure --startup-project src/DeliveryApp.Api

3. **Configuração**: Certifique-se de configurar a ConnectionString e as definições do KafkaConfig no seu appsettings.json, apontando para os endereços dos containers.



## ⚠️ Status do Projeto: PoC (Proof of Concept)

Este projeto é uma **Prova de Conceito (PoC)** focada na validação da arquitetura e da integração entre componentes. O sistema está em constante evolução para se tornar um produto pronto para escala.

### Próximos passos:

- **Serviço de Notificação:**
  - Implementação real de disparos (E-mail/Push) dentro do DeliveryApp.Worker.
- **Segurança:**
    - Implementação de **Autenticação e Autorização baseada em JWT (JSON Web Token)**.
- **Resiliência e Mensageria:**
    - Implementação de **Polly** para estratégias de retentativa (Retry) e tolerância a falhas.
    - Configuração de **DLQ (Dead Letter Queues)** no Kafka para processamento seguro de mensagens com falha.
- **Melhorias na API:**
    - **Paginação:** Implementação de paginação eficiente em endpoints de listagem.
    - **Idempotência:** Garantia de segurança contra requisições duplicadas.
    - **Versionamento:** Versionamento de API para evolução contínua sem quebrar contratos.
- **Testes:**
    - Desenvolvimento de testes unitários e de integração utilizando xUnit e Moq para garantir a qualidade do código.
- **Observabilidade:**
    - Logs estruturados e Tracing distribuído para monitoramento de ponta a ponta.
- **Frontend:**
    - Desenvolvimento de interface Web para consumo da API utilizando React em JS e TypeScript.