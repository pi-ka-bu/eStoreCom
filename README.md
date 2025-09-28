# eStoreCom - Microservices E-Commerce Platform

A modern, microservices-based e-commerce system built with .NET 8, React, and Module Federation architecture.

## 🏗️ Architecture Overview

### Technology Stack
- **Backend**: .NET 8 Web API with Domain-Driven Design
- **Frontend**: React 18 with Module Federation (Micro-frontends)
- **Database**: MS SQL Server with Entity Framework Core
- **State Management**: Zustand + React Query
- **UI Framework**: Material-UI (MUI)
- **Build Tools**: Webpack Module Federation

### Services Architecture
```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Shell App     │    │  Catalog API    │    │  Orders API     │
│  (Port 3000)    │    │  (Port 7001)    │    │  (Port 7002)    │
│                 │    │                 │    │                 │
│ ┌─────────────┐ │    │ ┌─────────────┐ │    │ ┌─────────────┐ │
│ │   Catalog   │ │◄───┤ │   Domain    │ │    │ │   Domain    │ │
│ │  (Port 3001)│ │    │ │ Application │ │    │ │ Application │ │
│ └─────────────┘ │    │ │Infrastructure│ │    │ │Infrastructure│ │
│                 │    │ └─────────────┘ │    │ └─────────────┘ │
│ ┌─────────────┐ │    └─────────────────┘    └─────────────────┘
│ │   Orders    │ │              │                       │
│ │  (Port 3002)│ │              │                       │
│ └─────────────┘ │              ▼                       ▼
└─────────────────┘    ┌─────────────────┐    ┌─────────────────┐
                       │  Catalog DB     │    │  Orders DB      │
                       │   (LocalDB)     │    │   (LocalDB)     │
                       └─────────────────┘    └─────────────────┘
```

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- Node.js 18+ and npm
- SQL Server LocalDB
- Visual Studio 2022 or VS Code

### Backend Setup

1. **Clone and navigate to project**
   ```bash
   git clone <repository-url>
   cd Sqlink_
   ```

2. **Restore .NET packages**
   ```bash
   dotnet restore
   ```

3. **Update database (run from solution root)**
   ```bash
   # Catalog Service
   dotnet ef database update --project src/Services/Catalog/Catalog.Infrastructure --startup-project src/Services/Catalog/Catalog.API

   # Orders Service  
   dotnet ef database update --project src/Services/Orders/Orders.Infrastructure --startup-project src/Services/Orders/Orders.API
   ```

4. **Start backend services**
   ```bash
   # Terminal 1 - Catalog API
   cd src/Services/Catalog/Catalog.API
   dotnet run

   # Terminal 2 - Orders API
   cd src/Services/Orders/Orders.API
   dotnet run
   ```

### Frontend Setup

1. **Install dependencies for all frontend apps**
   ```bash
   # Shell Application
   cd src/Web/Shell
   npm install

   # Catalog Remote
   cd ../Catalog
   npm install

   # Orders Remote
   cd ../Orders
   npm install
   ```

2. **Start frontend applications**
   ```bash
   # Terminal 3 - Shell (Host)
   cd src/Web/Shell
   npm run dev

   # Terminal 4 - Catalog Remote
   cd src/Web/Catalog
   npm run dev

   # Terminal 5 - Orders Remote
   cd src/Web/Orders
   npm run dev
   ```

### Access Applications

- **Shell Application**: http://localhost:3000
- **Catalog Remote**: http://localhost:3001 (standalone)
- **Orders Remote**: http://localhost:3002 (standalone)
- **Catalog API**: https://localhost:7001/swagger
- **Orders API**: https://localhost:7002/swagger

## 📁 Project Structure

```
Sqlink_/
├── src/
│   ├── Services/
│   │   ├── Catalog/
│   │   │   ├── Catalog.API/          # Web API layer
│   │   │   ├── Catalog.Application/  # CQRS commands/queries
│   │   │   ├── Catalog.Domain/       # Domain entities/events
│   │   │   ├── Catalog.Infrastructure/ # EF Core, repositories
│   │   │   └── Catalog.Tests/        # Unit/integration tests
│   │   └── Orders/
│   │       ├── Orders.API/           # Web API layer
│   │       ├── Orders.Application/   # CQRS commands/queries
│   │       ├── Orders.Domain/        # Domain entities/events
│   │       ├── Orders.Infrastructure/ # EF Core, HTTP clients
│   │       └── Orders.Tests/         # Unit/integration tests
│   └── Web/
│       ├── Shell/                    # Module Federation host
│       ├── Catalog/                  # Catalog remote module
│       └── Orders/                   # Orders remote module
├── PLANNING.md                       # Architecture documentation
├── TASKS.md                          # Development tasks
├── REMIND.md                         # AI agent reminders
└── README.md                         # This file
```

## 🔧 Development

### Backend Development

#### Domain-Driven Design Structure
- **Domain Layer**: Entities, value objects, domain events, business rules
- **Application Layer**: CQRS commands/queries, DTOs, validation
- **Infrastructure Layer**: EF Core, repositories, external services
- **API Layer**: Controllers, middleware, configuration

#### Key Features
- **Product Management**: CRUD operations with inventory tracking
- **Order Management**: Order lifecycle with status transitions
- **Health Checks**: Service monitoring endpoints
- **CORS Support**: Cross-origin requests for frontend integration
- **Swagger Documentation**: Interactive API documentation

### Frontend Development

#### Module Federation Architecture
- **Shell Application**: Host that loads remote modules
- **Remote Modules**: Independent micro-frontends
- **Shared Dependencies**: React, MUI, Router shared across modules

#### Key Features
- **Product Catalog**: Browse, search, and manage products
- **Shopping Cart**: Add items and manage cart state
- **Order Management**: View and track orders
- **Responsive Design**: Mobile-first Material-UI components

### Testing

```bash
# Backend tests
dotnet test

# Frontend tests (when implemented)
cd src/Web/Shell && npm test
cd src/Web/Catalog && npm test
cd src/Web/Orders && npm test
```

## 🔍 API Endpoints

### Catalog Service (Port 7001)
- `GET /api/products` - List all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product
- `POST /api/products/{id}/stock/add` - Add inventory
- `POST /api/products/{id}/stock/remove` - Remove inventory
- `GET /api/products/reorder` - Get products needing reorder

### Orders Service (Port 7002)
- `GET /api/orders` - List all orders
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create new order
- `PUT /api/orders/{id}` - Update order
- `DELETE /api/orders/{id}` - Cancel order

### Health Checks
- `/health` - Overall health status
- `/health/ready` - Readiness checks
- `/health/live` - Liveness checks

## 🐛 Known Issues

### Module Federation Error
Currently experiencing "Shared module is not available for eager consumption" error in the frontend applications. This is a known webpack Module Federation issue that we're actively working to resolve.

**Temporary Workaround**: Backend APIs are fully functional and can be tested via Swagger UI.

## 🤝 Contributing

1. Follow the established patterns in `PLANNING.md`
2. Update `TASKS.md` when completing work
3. Keep files under 500 lines of code
4. Add comprehensive tests for new features
5. Update documentation as needed

## 📚 Additional Documentation

- **PLANNING.md**: Detailed architecture and design decisions
- **TASKS.md**: Development progress and task tracking
- **REMIND.md**: AI agent reminders and patterns
- **Swagger UI**: Interactive API documentation at service endpoints

## 🔮 Future Enhancements

- Authentication and Authorization
- Real-time updates with SignalR
- Advanced search capabilities
- Order history and tracking
- Analytics and reporting
- Docker containerization
- Kubernetes deployment
