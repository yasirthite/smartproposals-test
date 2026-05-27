# Smart Proposals API (.NET 10)

A minimal Web API built with .NET 9 providing authentication endpoints for the Smart Proposals application.

## 🚀 Features

- **Authentication System**: User registration and login with JWT tokens
- **Database**: PostgreSQL with Entity Framework Core
- **Security**: BCrypt password hashing, JWT authentication
- **CORS**: Configured for React frontends and production domains
- **Minimal APIs**: Clean, simple endpoint definitions

## 📊 API Endpoints

### Base URL
- **Development**: `https://localhost:{port}` (port assigned automatically)
- **Production**: Configure as needed

### Authentication Endpoints

#### 1. User Registration
```http
POST /api/auth/register
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com", 
  "password": "securepassword"
}
```

**Success Response (201 Created):**
```json
{
  "message": "User registered successfully.",
  "user": {
    "id": "john@example.com",
    "name": "John Doe"
  }
}
```

#### 2. User Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "securepassword"
}
```

**Success Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "john@example.com", 
    "name": "John Doe"
  }
}
```

## 🛠️ Tech Stack

- **.NET 9**: Latest .NET framework with minimal APIs
- **Entity Framework Core**: ORM with PostgreSQL provider
- **PostgreSQL**: Neon database for data storage
- **BCrypt.Net**: Secure password hashing
- **JWT**: JSON Web Tokens for authentication
- **System.IdentityModel.Tokens.Jwt**: JWT implementation

## 🏗️ Project Structure

```
├── Data/
│   └── ApplicationDbContext.cs    # Entity Framework DbContext
├── DTOs/
│   └── AuthDTOs.cs               # Data Transfer Objects
├── Models/
│   └── User.cs                   # User entity model
├── Services/
│   └── JwtService.cs             # JWT token generation
├── Properties/
│   └── launchSettings.json       # Development settings
├── Program.cs                    # Application entry point & endpoints
├── appsettings.json              # Configuration
└── smart-proposals-api.csproj    # Project file
```

## 🚀 Getting Started

### Prerequisites
- .NET 9 SDK
- PostgreSQL database (Neon connection provided)

### Running the Application

1. **Install dependencies** (done automatically on build):
   ```bash
   dotnet restore
   ```

2. **Build the project**:
   ```bash
   dotnet build
   ```

3. **Run the application**:
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:{port}` (port shown in console output).

### Database

The application automatically creates the database tables on startup using Entity Framework Core migrations. The Users table includes:

- `Id` (GUID, Primary Key)
- `Email` (Unique, Required)
- `Name` (Max 50 characters, Required)
- `PasswordHash` (BCrypt hashed, Required)
- `CreatedAt` (UTC timestamp)

## 🔧 Configuration

### Environment Variables
- `NEON_CONNECTION_STRING`: PostgreSQL connection string
- `Jwt__Key`: Secret key for JWT token signing (or use Jwt:Key in appsettings)
- `Jwt__Issuer`: JWT token issuer (or use Jwt:Issuer in appsettings)
- `Jwt__Audience`: JWT token audience (or use Jwt:Audience in appsettings)

### CORS Configuration
Configured to allow requests from:
- `http://localhost:3000` (React dev server)
- `http://localhost:3001` (Alternative dev port)
- `http://localhost:5173` (Vite dev server)
- `https://localhost:5173` (Vite HTTPS)
- `https://smartproposals.ai.webengineers.co.in` (Production)

## 🔒 Security Features

1. **Password Security**: All passwords are hashed using BCrypt before storage
2. **JWT Tokens**: 1-hour expiration time with secure signing
3. **Input Validation**: Email format and required field validation
4. **Unique Constraints**: Email uniqueness enforced at database level
5. **HTTPS**: Enforced in non-development environments

## 📝 API Response Formats

### Success Responses
- **Register**: 201 Created with user info
- **Login**: 200 OK with JWT token and user info

### Error Responses
- **400 Bad Request**: Invalid input data
- **401 Unauthorized**: Invalid credentials
- **409 Conflict**: User already exists
- **500 Internal Server Error**: Unexpected server errors

## 🧪 Testing

Use tools like Postman, curl, or your frontend application to test the endpoints:

```bash
# Register a new user
curl -X POST https://localhost:7296/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"name":"Test User","email":"test@example.com","password":"password123"}'

# Login
curl -X POST https://localhost:7296/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"password123"}'
```

## 🔄 Development Notes

- Database tables are created automatically on first run
- JWT secret should be replaced in production
- CORS is configured for development and production domains
- All endpoints use minimal API syntax for simplicity
- Validation is handled using Data Annotations

## 📦 Dependencies

- `Npgsql.EntityFrameworkCore.PostgreSQL` (9.0.4): PostgreSQL provider
- `BCrypt.Net-Next` (4.0.3): Password hashing
- `System.IdentityModel.Tokens.Jwt` (8.14.0): JWT tokens

Built with ❤️ using .NET 9 Minimal APIs
