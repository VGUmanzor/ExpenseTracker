# ExpenseTracker
Tracker for expenses and income
# 📊 Expense Tracker App


QUERYS

CREATE DATABASE ExpenseTrackerDb;
CREATE TABLE Users(
userId INT PRIMARY KEY IDENTITY(1,1),
email VARCHAR (100) NOT NULL UNIQUE,
passwordHash VARCHAR(50) NOT NULL
);
CREATE TABLE Category(
categoryId INT PRIMARY KEY IDENTITY(1,1),
categoryName VARCHAR(50) NOT NULL,
);
CREATE TABLE Transactions(
transactionsId INT PRIMARY KEY IDENTITY(1,1),
userId INT FOREIGN KEY REFERENCES Users(userId),
categoryId INT FOREIGN KEY REFERENCES Category(categoryId),
type NVARCHAR(10) CHECK (type IN ('income', 'expense')),
amount DECIMAL (10,2),
date DATE NOT NULL
);
ALTER TABLE Transactions
ADD description VARCHAR(100);


**Expense Tracker App** es una aplicación web desarrollada con **React** para gestionar y visualizar tus gastos personales. Permite a los usuarios registrarse, iniciar sesión y llevar un control detallado de sus ingresos y egresos.

---

## 🚀 Características

- Registro y autenticación de usuarios (JWT)
- Registro de gastos e ingresos
- Visualización del historial de transacciones
- Gráficos de gastos por categoría
- Interfaz intuitiva y responsiva

---

## 🛠️ Instalación del Frontend

1. Clona el repositorio:
   ```bash
   git clone https://github.com/tuusuario/expense-tracker-react.git
Instala las dependencias:


cd expense-tracker-react
npm install
Inicia la aplicación:


npm start
🧩 Backend
El backend está desarrollado en .NET 8 con C# 12 y utiliza Entity Framework Core para la gestión de base de datos (por defecto usa SQL Server). Expone una API RESTful para operaciones de usuarios, transacciones y categorías, e implementa autenticación basada en JWT.

🔧 Tecnologías principales
ASP.NET Core Web API

Entity Framework Core

SQL Server

Autenticación JWT

📌 Endpoints principales
POST /api/users/register — Registro de usuario

POST /api/auth/login — Login y obtención de token JWT

GET|POST|PUT|DELETE /api/transaction — CRUD de transacciones (requiere autenticación)

GET /api/transaction/piechart — Datos para gráficos de gastos por categoría

GET /api/category — Listado de categorías

⚙️ Configuración y ejecución del Backend
Clona el repositorio del backend o navega a la carpeta /backend si está incluida.

Restaura las dependencias y aplica las migraciones:

dotnet restore
dotnet ef database update
Inicia el backend:

dotnet run
Configura la URL base del backend en el frontend si es necesario.

Nota: Asegúrate de tener configurada correctamente la cadena de conexión a tu base de datos en appsettings.json.

🤝 Contribuciones
¡Las contribuciones son bienvenidas!
Por favor, abre un Issue o Pull Request si tienes sugerencias, errores o mejoras que quieras compartir.

🌐 English Version
📊 Expense Tracker App
Expense Tracker App is a web application built with React to manage and visualize your personal expenses. It allows users to register, log in, and track their income and expenses in detail.

🚀 Features
User registration and JWT authentication

Record income and expenses

View transaction history

Expense pie charts by category

Intuitive and responsive interface

🛠️ Frontend Setup
Clone the repository:


git clone https://github.com/yourusername/expense-tracker-react.git
Install dependencies:


cd expense-tracker-react
npm install
Start the app:
npm start
🧩 Backend
The backend is built with .NET 8 using C# 12 and Entity Framework Core with default SQL Server. It provides a RESTful API and implements JWT-based authentication.

🔧 Key Technologies
ASP.NET Core Web API

Entity Framework Core

SQL Server

JWT Authentication

📌 Main Endpoints
POST /api/users/register — Register user

POST /api/auth/login — Login and get JWT token

GET|POST|PUT|DELETE /api/transaction — Transaction CRUD (requires auth)

GET /api/transaction/piechart — Chart data by category

GET /api/category — List categories

⚙️ Backend Setup
Clone the backend repository or go to /backend folder.

Restore dependencies and apply migrations:

dotnet restore
dotnet ef database update
Run the backend:

dotnet run
Update the backend base URL in the frontend if needed.

Note: Make sure to set the correct DB connection string in appsettings.json.

🤝 Contributions
Contributions are welcome!
Please open an issue or pull request with your suggestions or improvements.