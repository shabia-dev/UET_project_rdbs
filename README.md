# Restaurant Operations Management System

An academic web development and Object-Oriented Programming project by students of UET Lahore.

## About the Project

The Restaurant Operations Management System is a web-based application developed using C# and ASP.NET Core MVC. It is designed to simplify restaurant operations by providing a centralized platform for managing menu items, customer orders, reservations, staff accounts, and inventory.

The application uses Microsoft SQL Server for database management and Entity Framework Core for database operations.

## Technologies Used

- **Language:** C#
- **Framework:** ASP.NET Core MVC (.NET 10)
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Frontend:** HTML, CSS, JavaScript, Razor Views
- **Email Service:** MailKit (for OTP verification)
- **Development Environment:** Visual Studio Code

## Main Modules

- **Dashboard:** Overview of restaurant operations and business activity.
- **Authentication:** Admin and staff login with email OTP verification.
- **Menu Management:** Manage restaurant menu items and prices.
- **Order Management:** Handle customer orders and order details.
- **Reservation Management:** Manage customer reservations.
- **Staff Management:** Manage staff accounts and access.
- **Inventory Management:** Track ingredients and stock information.
- **Analytics:** View business and sales-related information.

## Object-Oriented Programming

The project applies OOP principles through a structured application architecture, including:

- Classes and objects
- Encapsulation
- Separation of responsibilities
- Model-based data representation
- Service-based business logic

The application follows the ASP.NET Core MVC architecture, separating models, views, controllers, and services.

## Database

Microsoft SQL Server is used to store and manage application data.

Main database entities include:

- UserAccounts
- MenuItems
- Orders
- OrderItems
- Ingredients
- Reservations
- OtpChallenges

Entity Framework Core is used to interact with the database through the application's DbContext.

## Security

- Role-based access for Admin and Staff.
- Email-based OTP verification.
- Application credentials and sensitive configuration stored using .NET User Secrets.

## Project Setup

**Requirements:**
- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio Code or another compatible IDE

**Run the application:**

```bash
dotnet restore
dotnet build
dotnet run
```

Configure the SQL Server connection string and required application secrets before running the project.

## Group Members / Collaborators

- **SHABIA HAIDER** – 2026(S)-BDA-25
- **BISMAH ATIF** – 2026(S)-BDA-33
- **HADIA ARSHAD** – 2026(S)-BDA-34
- **AYESHA SAJJAD** – 2026(S)-BDA-41

## Institution

University of Engineering and Technology (UET), Lahore

OOP Lab Project — Fall 2026
