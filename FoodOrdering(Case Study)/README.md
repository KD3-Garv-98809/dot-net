# 🍔 Online Food Ordering System: Backend API

> **Case Study | DOTNET**
> Submitted by **Garv Kumar** (Roll No: 98809)

---

## 📌 Overview
Ordering food through a phone has become a part of daily life. This case study covers the server side of a basic food ordering application. There is no user interface, so every endpoint is checked through Postman.

## ❓ The Problem
A small restaurant currently accepts orders over phone calls. This can lead to mistakes while noting them down, and no reliable record of past orders is kept. The solution should let a customer create an account, browse the menu, order food and look up earlier orders.

## 🎯 What I Wanted to Learn
- How REST APIs function
- Linking an ASP.NET Core application to SQL Server through Entity Framework Core
- Securing login with JWT tokens
- Keeping passwords safe with BCrypt hashing
- Handling food image uploads

## 🛠️ Tech Stack
- **Framework:** ASP.NET Core Web API (.NET 8)
- **Data access:** Entity Framework Core
- **Database:** SQL Server
- **Authentication:** JWT
- **Password security:** BCrypt.Net
- **API testing:** Postman

## 📂 Project Layout
```
FoodOrdering/
├── Controllers/     AccountController, MenuController, CartOrderController
├── Models/          User, Food, Order, OrderDetail, FoodDbContext, ApiResponse, ResponseBuilder
├── DTOs/            RegisterRequest, LoginRequest, ChangeMobileRequest, NewFoodRequest, CheckoutRequest, CartLineRequest
├── Properties/      launchSettings.json
├── wwwroot/foodImages/
├── appsettings.json
├── database.sql
└── Program.cs
```
- **Controllers** receive and process incoming requests.
- **Models** mirror the database tables.
- **DTOs** accept only the fields a user is permitted to send.

## 🗄️ Database
- **Users:** `Uid` (PK), `Name`, `Email` (unique), `Password`, `Mobile`
- **Food:** `Fid` (PK), `Name`, `Price`, `Description`, `ImageFilename`
- **Orders:** `Oid` (PK), `Uid` (FK), `TotalAmount`, `OrderDate`
- **OrderDetails:** `OdId` (PK), `Oid` (FK), `Fid` (FK), `Quantity`, `Price`

**Relationships:** a user may place several orders, and each order may contain several items.

## 🚀 Getting Started
1. Execute the `database.sql` script in SSMS.
2. Verify the connection string inside `appsettings.json` (SQL Express users should set `Server=.\\SQLEXPRESS`).
3. On the first run only, trust the development certificate:
   ```bash
   dotnet dev-certs https --trust
   ```
4. Start the application:
   ```bash
   dotnet run
   ```
5. In Postman, send requests to `https://localhost:7167`.

*Scaffolding is not required, as the model classes were coded manually to match the tables.*

## 🔗 Endpoints

### Account
| Endpoint | Purpose | Token required |
|---|---|---|
| `POST /user/signup` | Create an account | No |
| `POST /user/signin` | Log in and receive a token | No |
| `GET /user` | See your profile | Yes |
| `PUT /user/mobile` | Update your mobile number | Yes |
| `DELETE /user` | Remove your account | Yes |

### Menu and Orders
| Endpoint | Purpose | Token required |
|---|---|---|
| `POST /food` | Add a dish with its picture | Yes |
| `GET /food/menu` | Browse the menu | No |
| `POST /order` | Place an order | Yes |
| `GET /order` | View your orders | Yes |

🔐 Protected endpoints expect this header: `Authorization: Bearer <token>`

## 🧪 Example Requests
**Register**
```json
{ "name": "Ravi Kumar", "email": "ravi@example.com", "password": "pass123", "mobile": "9876543210" }
```
**Log in**
```json
{ "email": "ravi@example.com", "password": "pass123" }
```
**Add a dish** (sent as form-data): `name`, `price`, `description`, `image`

**Order food** (pick a food id from the menu)
```json
{ "cartItems": [ { "fid": 1, "quantity": 2 } ] }
```
**Response format** (the same for every request)
```json
{ "status": "success", "data": "Signup successful.", "error": null }
```

## ⚙️ How It Works
1. **Sign up:** the password is hashed before saving, so the original is never stored.
2. **Sign in:** the password is verified and a token valid for 2 hours is issued.
3. **Order:** the server reads prices from the database and calculates the total itself, which stops anyone from tampering with prices from outside.

## ⚠️ Current Limitations
- Without an admin role, any logged-in user is able to add food.
- Online payment and order status are not supported.

## 🔮 What Comes Next
Planned additions include an admin login, order tracking, payments and a frontend built with React.

## ✅ Conclusion
This case study showed me the path a request takes from Postman to the controller and on to the database. It also taught me the importance of password hashing and the role of tokens in protecting an API.
