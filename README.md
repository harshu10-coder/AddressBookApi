## 📘 Address Book API
Address Book API is a backend project that allows users to manage their personal contacts efficiently.
It is built using ASP.NET Core Web API, Entity Framework Core, and JWT Authentication with Role-Based Authorization.

This API supports CRUD (Create, Read, Update, Delete) operations for contacts,
while JWT ensures authentication and roles (Admin/User) handle authorization.
---

## 🚀 Features

- 🔐 **JWT Authentication & Role-Based Authorization**  
- 🧾 **CRUD Operations** on Contacts  
- 🧠 **Entity Framework Core** for database management  
- 📂 **Layered Architecture** (Controller, Service, Model, Data)  
- 🧰 **Swagger Integration** for API testing  
- 💾 **SQL Server** Database Connection  

---

## 🧩 Tech Stack

| Category | Technology |
|-----------|-------------|
| Framework | ASP.NET Core Web API |
| Language | C# |
| Database | SQL Server |
| ORM      | Entity Framework Core |
| Authentication | JWT (JSON Web Token) |
| Architecture | RESTful API |
| Testing Tool | Swagger UI |
| IDE | Visual Studio 2022 |

---

## 🗂️ Project Structure

```
AddressBookApi/
│
├── Controllers/
│   └── ContactsController.cs, AuthController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Models/
│   ├── Contact.cs
│   └── User.cs,Role
│
├── Services/
│   ├── IContactService.cs
│   └── ContactService.cs, BetterContactServices.cs
│
├── Helpers/
│   └── JwtHelper.cs
│
├── Program.cs
└── appsettings.json
```

---

## ⚙️ Setup Instructions

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/harshu10-coder/AddressBookApi.git
cd AddressBookApi
```

### 2️⃣ Configure Database
`appsettings.json` Update your Connection String here:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=AddressBookDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3️⃣ Apply Migrations
```bash
dotnet ef database update
```

### 4️⃣ Run the Application
```bash
dotnet run
```

Open Swagger UI:  
👉 **https://localhost:5001/swagger**

---

## 🔑 Authentication (JWT)

- When a user logs in a **JWT Token** is generated.  
- The token must be pasted into the **Authorize button** in Swagger.  
- Only users with a valid token can access the protected endpoints.
- 
Example Token Format:
```
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## 📍 API Endpoints

### 🔸 Auth Endpoints
| Method | Endpoint | Description |
|--------|-----------|-------------|
| POST | `/api/Auth/register` | Register new user |
| POST | `/api/Auth/login` | Login and get JWT token |

### 🔸 Contact Endpoints
| Method | Endpoint | Description | Access |
|--------|-----------|-------------|--------|
| GET | `/api/Contacts/allcontacts/all` | Get all contacts | Admin, User |
| GET | `/api/Contacts/Contactedbyid/{id}` | Get contact by ID | Admin, User |
| POST | `/api/Contacts/CreateContact/add` | Add a new contact | Admin |
| PUT | `/api/Contacts/UpdateContact/{id}` | Update a contact | Admin |
| DELETE | `/api/Contacts/deleteContact/{id}` | Delete a contact | Admin |

---

## 🔐 Role-Based Authorization
| Role | Permissions |
|------|--------------|
| **Admin** | Can Create, Update, Delete, and View all contacts |
| **User** | Can only View contacts |

---

## 🧠 Learning Goals

- ASP.NET Core Web API development  
- Using Entity Framework Core for database interaction  
- Understanding JWT-based authentication  
- Implementing role-based authorization  
- Building RESTful API endpoints  
- Testing API with Swagger  

---
## 🧰 Requirements
- .NET 8 SDK or higher  
- SQL Server (local or remote)  
- Visual Studio 2022 or VS Code  
- Postman / Swagger for testing


## 🧑‍💻 Author

**Harsh Kumar**  
🎓 BCA Student | 💻 Aspiring Full Stack Dot Net Developer  
🔹 Skills: ASP.NET Core |Asp.NET WebApi| SQL Server | Oracle | HTML | CSS | Bootstrap | C# |  
🌐 GitHub: [harshu10-coder](https://github.com/harshu10-coder)

---

## 💫 Future Enhancements
- ✅ Add refresh token mechanism  
- ✅ Integrate frontend using ASP.NET MVC or React  
- ✅ Deploy API to Azure or Render  

---

## ⭐ Support
If you found this project useful, don’t forget to Star ⭐ it!
It helps motivate me and encourages more new projects 🚀
---

## 🏷️ Tags
`aspnet-core` • `webapi` • `restapi` • `jwt-authentication` • `entity-framework-core` • `sql-server` • `dotnet`
