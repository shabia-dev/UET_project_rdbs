# The Ember Table — Restaurant Operations & Intelligence System

A web-based restaurant management application developed using ASP.NET Core MVC, C#, Entity Framework Core and Microsoft SQL Server.

The system combines restaurant administration functionality with a public-facing restaurant website.

## Technology Stack

- **Backend:** C# and ASP.NET Core MVC
- **Framework:** .NET 10
- **Frontend:** HTML, CSS, JavaScript and Razor Views
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Authentication:** Cookie-based authentication with email OTP verification
- **Version Control:** Git and GitHub

## Main Features

### Public Restaurant Website
- Restaurant homepage and navigation.
- Food menu with images and item details.
- Customer-facing reservation page.
- Shopping cart and checkout pages.
- Order confirmation page.
- Responsive, clean visual design.

### Administrative Management System
- Secure login with email OTP verification.
- Admin and Staff roles with role-based access.
- Dashboard with database-backed KPIs and revenue analytics.
- Menu management.
- Order creation and order-status management.
- Inventory records and low-stock indicators.
- Reservation management.
- Staff account management.
- Analytics and best-selling item information.

### Authentication and Security
- Email-based one-time password verification.
- Five-minute OTP expiry.
- Maximum three OTP sends per active challenge.
- Maximum three incorrect verification attempts.
- OTP values stored as SHA-256 hashes.
- Role-based authorization for administrative functionality.

**Development note:** The current demonstration uses a configured testing recipient for OTP delivery. Dynamic delivery to each account's registered email can be implemented as a future enhancement.

## Requirements

- .NET 10 SDK
- Git
- Microsoft SQL Server or SQL Server LocalDB
- Visual Studio Code with C# Dev Kit, or Visual Studio

## 1. Clone the Repository

Clone the public website development branch:

```bash
git clone --branch feature/public-customer-website --single-branch https://github.com/shabia-dev/UET_project_rdbs.git
```

Open the cloned project folder in VS Code:

```bash
cd UET_project_rdbs
code .
```

## 2. Restore Dependencies

Open a terminal in the directory containing `RestaurantOperations.csproj`.

Run:

```bash
dotnet restore
dotnet build
```

## 3. Configure SQL Server

The application requires a working SQL Server connection.

Configure `ConnectionStrings:RestaurantDb` in `appsettings.json` to match your local SQL Server installation.

Example for a local SQL Server instance:

```json
{
  "ConnectionStrings": {
    "RestaurantDb": "Server=localhost;Database=RestaurantOperationsDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Make sure the SQL Server service is running and your Windows account has permission to access the database.

The application uses Entity Framework Core `EnsureCreated` to create the database and tables on first run.

## 4. Configure User Secrets

The initial administrator password must be configured using .NET User Secrets.

From the project directory, run:

```bash
dotnet user-secrets init
```

Set the administrator password:

```bash
dotnet user-secrets set "SeedAdmin:Password" "YOUR_DEVELOPMENT_PASSWORD"
```

The default administrator email is:

`admin@restaurant.local`

Do not commit real administrator passwords or other credentials to GitHub.

## 5. Configure Email OTP

Email delivery requires SMTP configuration.

The project uses MailKit for sending email.

Configure the email settings required by the application's `EmailSettings` configuration, using .NET User Secrets rather than committing credentials.

For Gmail, SMTP generally uses:

- SMTP server: `smtp.gmail.com`
- Port: `587`
- SSL/TLS: enabled
- Password: Google App Password

Never use or commit your normal Gmail password.

The OTP testing recipient is configured separately in the development setup.

## 6. Run the Application

Set the development environment in PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

Start the application:

```bash
dotnet run
```

Open the local URL displayed in the terminal.

## Project Structure

| Directory / File | Purpose |
|---|---|
| Controllers | Handle incoming requests and application workflows |
| Models | Define application data entities |
| Data | Database context and data seeding |
| Services | Authentication, OTP and email functionality |
| ViewModels | Models used to transfer data between controllers and views |
| Views | Razor pages and application interfaces |
| wwwroot | CSS, JavaScript, images and other static assets |
| appsettings.json | Application configuration |

## Important Development Notes

- The public-facing website and administrative management system are part of the same ASP.NET Core MVC application.
- Administrative functionality is protected through authentication and role-based authorization.
- OTP verification currently uses a configured testing recipient.
- Automatic ingredient deduction based on recipes is not implemented.
- Advanced table allocation and reservation workflows are future enhancements.
- The application should be tested using the actual local database and configuration before deployment.

## Contributors

Developed as a group academic project.

**Project:** The Ember Table — Restaurant Operations & Intelligence System

**Repository:** https://github.com/shabia-dev/UET_project_rdbs.git