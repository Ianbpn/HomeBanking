# HomeBanking 🏦

API REST de banca online hecha con **ASP.NET Core (.NET 8)**, **Entity Framework Core** y **SQL Server**, con un front en HTML, CSS y JavaScript que la consume.

> **EN:** Online banking REST API built with ASP.NET Core (.NET 8), EF Core and SQL Server. Clients can sign up, open multiple accounts, request debit and credit cards, transfer money and apply for loans. Layered architecture (Controllers → Services → Repositories) with DTOs, cookie authentication, authorization policies, EF migrations, Swagger and a Dockerfile.

## Funcionalidades

- **Clientes:** registro, login y logout con autenticación por cookies.
- **Cuentas:** cada cliente puede tener varias cuentas y abrir nuevas.
- **Tarjetas:** pedido de tarjetas de débito y crédito, con tipo y color (Gold, Silver, Titanium).
- **Transferencias:** entre cuentas, validando saldo y titularidad, con registro de débito y crédito.
- **Préstamos:** Hipotecario, Personal, Automotriz y Amigable, cada uno con monto máximo y cuotas permitidas.
- **Administración:** endpoints protegidos con la política `AdminOnly`.

## Arquitectura

```
Controllers/            → endpoints de la API (api/clients, api/accounts, api/cards, api/loans, api/transactions, api/auth)
Services/               → lógica de negocio, detrás de interfaces (IAccountsService, ILoanService…)
Repositories/           → acceso a datos con un RepositoryBase genérico y un repositorio por entidad
Models/                 → entidades de EF Core, HomeBankingContext y DBInitializer (datos de ejemplo)
DTOs/                   → objetos de entrada y salida, para no exponer las entidades
Exceptions/             → CustomException con el código HTTP que corresponde a cada error
Migrations/             → migraciones de Entity Framework
wwwroot/                → front en HTML, CSS y JavaScript (login, cuentas, tarjetas, transferencias, préstamos)
```

- Inyección de dependencias para repositorios y servicios (`Program.cs`).
- Autorización por políticas: `ClientOnly` y `AdminOnly`, basadas en claims.
- Swagger disponible en desarrollo, en `/swagger`.

## Endpoints principales

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/auth/login` · `/api/auth/logout` | Iniciar y cerrar sesión |
| POST | `/api/clients` | Registrar un cliente |
| GET | `/api/clients/current` | Datos del cliente logueado |
| GET · POST | `/api/clients/current/accounts` | Ver y crear cuentas |
| GET · POST | `/api/clients/current/cards` | Ver y pedir tarjetas |
| POST | `/api/transactions` | Hacer una transferencia |
| GET · POST | `/api/loans` | Ver préstamos disponibles y pedir uno |
| GET | `/api/clients` | Listar clientes (solo admin) |

## Stack

C# · ASP.NET Core 8 (Web API + Razor Pages) · Entity Framework Core 8 · SQL Server · Swagger / OpenAPI · Docker · HTML, CSS y JavaScript

## Cómo correrlo

**Requisitos:** [.NET 8 SDK](https://dotnet.microsoft.com/download) y SQL Server (sirve SQL Server Express o LocalDB).

1. Cloná el repo:
   ```bash
   git clone https://github.com/Ianbpn/HomeBanking.git
   cd HomeBanking
   ```
2. Por defecto, `appsettings.json` usa **SQL Server LocalDB** (viene con Visual Studio):
   ```json
   "MyDbConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HomeBankingDB;Trusted_Connection=True;TrustServerCertificate=true"
   ```
   Si usás otra instancia de SQL Server, cambiá `Server=` por la tuya.
3. Creá la base con las migraciones:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```
4. Ejecutá la aplicación:
   ```bash
   dotnet run
   ```
   Abrí `http://localhost:5020` para el front, o `http://localhost:5020/swagger` para probar la API.

Al arrancar, `DBInitializer` carga datos de ejemplo (clientes, cuentas, préstamos y tarjetas) si la base está vacía.

### Con Docker

```bash
docker build -t homebanking .
docker run -p 8080:8080 -e ConnectionStrings__MyDbConnection="<tu cadena de conexión>" homebanking
```

## Pruebas

Las reglas de transferencias y préstamos tienen pruebas unitarias con **xUnit** en `HomeBanking.Tests/`. Usan repositorios falsos en memoria, así que no hace falta SQL Server:

```bash
dotnet test
```

GitHub Actions compila el proyecto y corre las pruebas en cada push y pull request.

## Autor

**Ian Pereyra Noreiko** · [GitHub](https://github.com/Ianbpn) · [LinkedIn](https://www.linkedin.com/in/ian-pereyra-noreiko/)
