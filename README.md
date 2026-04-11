# E-Commerce Platform Backend
A highly scalable, event-driven backend for a modern e-commerce platform built with .NET. Designed with Clean Architecture principles, this system leverages GraphQL for flexible data fetching, Apache Kafka for asynchronous event processing, and implements the Transactional Outbox Pattern for reliable message delivery.

# 🚀 Tech Stack
Backend Framework: .NET (C#)

API Layer: GraphQL (HotChocolate)

Database: SQL Server (Entity Framework Core & FluentMigrator)

Caching: Redis

Message Broker: Confluent Kafka

Real-time Communication: SignalR

Authentication: JWT (JSON Web Tokens)

Frontend Ecosystem (Associated): React.js, Redux

# 🏗️ Architecture & Design Patterns
This project demonstrates advanced system design concepts to ensure maintainability, scalability, and data consistency across distributed boundaries:

Clean/Onion Architecture: Strict separation of concerns divided into API, Application, Core, and Infrastructure layers.

Event-Driven Architecture: Decoupled order and user processing using Apache Kafka with Avro schema registry.

Transactional Outbox Pattern: Engineered a dedicated Outbox.Worker service to guarantee exactly-once message publishing to Kafka, ensuring databases and message brokers remain eventually consistent without two-phase commits.

Repository Pattern: Abstracts data access logic for products, orders, and users.

Real-Time Capabilities: Implemented SignalR Hubs (e.g., SellerHub) for instantaneous dashboard updates and notifications.

# ✨ Key Features
GraphQL API: Optimized querying for e-commerce clients and an Admin Dashboard, reducing over-fetching and under-fetching of data.

Order Management System: Asynchronous order processing pipeline. Orders are published as events to Kafka topics, triggering downstream inventory and notification workflows.

Robust Inventory Control: Includes mechanisms for inventory locking during checkout.

Admin Dashboard: Comprehensive endpoints for managing product catalogs, promotional content, and viewing user metrics.

Review & Rating System: Support for user-generated product reviews and review image uploads.

Containerized Caching: Redis integration (via Docker) for high-performance retrieval of frequently accessed data, like available offers and session states.

# 📂 Project Structure
API/: GraphQL schemas, mutations, queries, and SignalR Hubs.

Application/: Business logic, AutoMapper profiles, application services, and Data Transfer Objects (DTOs).

Core/: Domain entities, enums, and repository interfaces.

Infrastructure/: Database contexts, concrete repository implementations, and FluentMigrator scripts.

KafkaProducer/: Kafka configuration, Avro schemas (OrderEvent, UserEvent), and topic publishers.

Outbox.Worker/: Background worker service responsible for polling the outbox table and publishing events to Kafka.

# 🛠️ Getting Started
Prerequisites
.NET SDK (8.0+)

SQL Server

Apache Kafka & Schema Registry

Docker & Docker Compose
