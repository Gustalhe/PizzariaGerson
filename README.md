# 🍕 PizzariaGerson

A comprehensive restaurant management system built with ASP.NET Core MVC, designed specifically for pizzerias and restaurants.

## 🏗️ Architecture

This project follows **Clean Architecture** principles with a layered approach:

```
PizzariaGerson/
├── PizzariaGerson.Web/          # Presentation Layer (MVC)
├── PizzariaGerson.API/          # API Layer (REST)
├── PizzariaGerson.Aplicacao/    # Application Layer (Business Logic)
├── PizzariaGerson.Infra/        # Infrastructure Layer (Data Access)
├── PizzariaGerson.Entidades/    # Domain Layer (Entities)
└── PizzariaGerson.Dominio.Teste/ # Test Layer (Unit Tests)
```

### 📋 Layer Responsibilities

- **Web Layer**: User interface, controllers, views, and client-side logic
- **API Layer**: RESTful web services and endpoints
- **Application Layer**: Business rules and application services
- **Infrastructure Layer**: Data access, external services, and cross-cutting concerns
- **Domain Layer**: Core business entities and domain models
- **Test Layer**: Unit tests and integration tests

## 🛠️ Technologies Used

### Backend

- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core MVC** - Web application framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 9.0** - Object-Relational Mapping (ORM)
- **C# 12** - Programming language

### Database

- **Microsoft SQL Server** - Primary database
- **SQL Server LocalDB** - Development database
- **Entity Framework Core** - Data access layer

### Frontend

- **Razor Pages** - Server-side rendering
- **Bootstrap 5** - CSS framework
- **jQuery** - JavaScript library
- **HTML5/CSS3** - Markup and styling

### Testing

- **MSTest** - Unit testing framework
- **Microsoft.NET.Test.Sdk** - Test SDK
- **Coverlet** - Code coverage tool

### Development Tools

- **Swagger/OpenAPI** - API documentation
- **Entity Framework Tools** - Database migrations
- **Visual Studio/VS Code** - IDE support

## 🗄️ Database Architecture

### Database Provider

- **Microsoft SQL Server** with **Entity Framework Core 9.0**

### Connection Configuration

```json
{
  "ConnectionStrings": {
    "Db": "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=PizzariaGerson;Integrated Security=True"
  }
}
```

### Database Schema

The system includes the following main entities:

- **`Pedido`** - Orders management
- **`ItemPedido`** - Order items
- **`Mesas`** - Table management
- **`Cliente`** - Customer information
- **`Produto`** - Product catalog

### Entity Relationships

- Orders have multiple items
- Orders belong to customers and tables
- Items reference products
- Tables have status tracking

## 🚀 Features

### Core Functionality

- **Table Management** - Real-time table status (Available, Occupied, Reserved, Blocked)
- **Customer Management** - Customer registration and CPF validation
- **Order Management** - Complete order lifecycle
- **Product Catalog** - Menu item management
- **Payment Processing** - Multiple payment methods support
- **Real-time Updates** - Live status updates

### Business Features

- **Order Creation** - Create new orders for tables
- **Item Management** - Add/remove items from orders
- **Quantity Control** - Update item quantities
- **Total Calculation** - Automatic order total calculation
- **Table Status** - Track table availability and occupancy
- **Customer Search** - Find customers by CPF

## 🏃‍♂️ Getting Started

### Prerequisites

- .NET 9.0 SDK
- SQL Server LocalDB
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd PizzariaGerson
   ```

2. **Restore dependencies**

   ```bash
   dotnet restore
   ```

3. **Build the solution**

   ```bash
   dotnet build
   ```

4. **Run the application**

   ```bash
   # Web Application
   dotnet run --project PizzariaGerson.Web

   # API
   dotnet run --project PizzariaGerson.API
   ```

5. **Access the application**
   - Web App: `https://localhost:5001`
   - API Swagger: `https://localhost:5000/swagger`

### Database Setup

1. Ensure SQL Server LocalDB is installed
2. Uncomment database configuration in `Program.cs`
3. Run Entity Framework migrations (if needed)

## 🧪 Testing

Run the test suite:

```bash
dotnet test
```

## 📚 API Documentation

The API includes comprehensive Swagger documentation available at:

- Development: `https://localhost:5000/swagger`
- Production: `https://your-domain.com/swagger`

### Main Endpoints

- `GET /api/pedido` - List orders
- `POST /api/pedido` - Create order
- `GET /api/pedido/{id}` - Get order details
- `PUT /api/pedido/{id}` - Update order
- `DELETE /api/pedido/{id}` - Delete order

## 🔧 Configuration

### Environment Settings

- **Development**: Uses LocalDB with integrated security
- **Production**: Configure connection string for production SQL Server

### App Settings

```json
{
  "ConnectionStrings": {
    "Db": "your-connection-string"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

## 📦 Project Structure

```
PizzariaGerson/
├── Controllers/          # MVC Controllers
├── Views/               # Razor Views
├── Models/              # View Models
├── wwwroot/             # Static files
├── Properties/          # Project properties
└── appsettings.json     # Configuration
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👨‍💻 Author

Developed as a training project for ASP.NET Core MVC learning.

---

**PizzariaGerson** - Modern restaurant management made simple! 🍕✨
