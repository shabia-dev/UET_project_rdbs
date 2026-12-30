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
- Online reservation page.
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
- Role-based authorization for administrative functionality.


## Requirements

- .NET 10 SDK
- Git
- Microsoft SQL Server or SQL Server LocalDB
- Visual Studio Code with C# Dev Kit, or Visual Studio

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

## Contributors

Developed as a group academic project.

**Project:** The Ember Table — Restaurant Operations & Intelligence System

**Repository:** https://github.com/shabia-dev/UET_project_rdbs.git