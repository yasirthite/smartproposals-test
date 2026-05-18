# 🤖 SMART PROPOSALS API CONTRACTS
## FOR AI AGENTS - UI/UX INTEGRATION GUIDE

> **Purpose**: This file contains complete API contracts, request/response schemas, error handling, and integration guidelines for AI agents to understand and integrate with the Smart Proposals API. All endpoints are documented with precise JSON examples, validation rules, and business logic.

## 📋 TABLE OF CONTENTS
1. [API Overview](#api-overview)
2. [Authentication & Authorization](#authentication--authorization)
3. [Common Response Formats](#common-response-formats)
4. [Authentication Endpoints](#authentication-endpoints)
5. [User Management Endpoints](#user-management-endpoints)
6. [Utility Endpoints](#utility-endpoints)
7. [Error Handling](#error-handling)
8. [Integration Examples](#integration-examples)

---

## 🔗 API OVERVIEW

### Base Information
- **Base URL**: `https://smart-proposals-api.azurewebsites.net` or `http://localhost:5000` or `https://api-smartproposals-fybfefdve6gfc8cb.centralindia-01.azurewebsites.net/`
- **API Version**: v1
- **Content-Type**: `application/json`
- **Authentication**: JWT Bearer Token
- **.NET Version**: .NET 9
- **Database**: PostgreSQL

### Available Roles
- **Admin**: Full access to all endpoints
- **User**: Limited access to user-specific endpoints

---

## 🔐 AUTHENTICATION & AUTHORIZATION

### JWT Token Usage
```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Token Expiration
- **Access Token**: 1 hour
- **Password Reset OTP**: 10 minutes (forgot password only)

---

## 📄 COMMON RESPONSE FORMATS

### Success Response Format
```json
{
  "message": "Operation successful",
  "data": {}, // Response payload
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### Error Response Format
```json
{
  "message": "Error description",
  "errors": ["Detailed error 1", "Detailed error 2"],
  "timestamp": "2024-01-15T10:30:00Z",
  "path": "/api/endpoint" // Optional
}
```

---

## 🔑 AUTHENTICATION ENDPOINTS

### 1. USER LOGIN
**Endpoint**: `POST /api/auth/login`  
**Authentication**: None required  
**Purpose**: Authenticate user and receive JWT token

#### Request
```json
{
  "email": "user@example.com",
  "password": "UserPassword123!"
}
```

#### Success Response (200) - Normal Login
```json
{
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "name": "John Doe",
      "role": "User",
      "mustChangePassword": false
    }
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Success Response (200) - First Login (Password Change Required)
```json
{
  "message": "Login successful. You must change your password to continue.",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "name": "John Doe",
      "role": "User",
      "mustChangePassword": true
    }
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Error Responses
**401 - Authentication Failed (Invalid Credentials)**
```json
{
  "message": "Authentication failed",
  "errors": ["Invalid email or password. Please check your credentials and try again."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**401 - Account Deactivated**
```json
{
  "message": "Account deactivated",
  "errors": ["Your account has been deactivated. Please contact the administrator for assistance."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Validation Rules
- **Email**: Required, valid email format, 5-100 characters
- **Password**: Required, 6-100 characters (for login)

#### Business Logic
- If `mustChangePassword` is `true`, UI should immediately redirect to change password screen
- User can access the system but should be forced to change password before proceeding

---

### 2. CHANGE PASSWORD
**Endpoint**: `POST /api/auth/change-password`  
**Authentication**: Required (JWT Token)  
**Purpose**: Change user's password (required for first-time users)

#### Request
```json
{
  "currentPassword": "TempPassword123!",
  "newPassword": "MyNewPassword123!"
}
```

#### Success Response (200)
```json
{
  "message": "Password changed successfully",
  "data": {
    "email": "user@example.com"
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Error Responses
**400 - Invalid Current Password**
```json
{
  "message": "Invalid current password",
  "errors": ["The current password is incorrect"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**400 - Validation Error**
```json
{
  "message": "Change password validation failed",
  "errors": ["New password must contain at least one uppercase letter"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**404 - User Not Found**
```json
{
  "message": "User not found",
  "errors": ["The user account does not exist"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Validation Rules
- **CurrentPassword**: Required, 6-100 characters
- **NewPassword**: Required, 8-100 characters, complex password requirements
- **New password must be different from current password**

#### Business Logic
- Automatically clears the `mustChangePassword` flag after successful password change
- User can access the full system after password change
- Requires valid JWT token

---

### 3. FORGOT PASSWORD
**Endpoint**: `POST /api/auth/forgot-password`  
**Authentication**: None required  
**Purpose**: Request password reset OTP via email

#### Request
```json
{
  "email": "user@example.com"
}
```

#### Success Response (200)
```json
{
  "message": "OTP has been sent to your email address. It will expire in 10 minutes",
  "data": {
    "email": "user@example.com"
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Validation Rules
- **Email**: Required, valid email format, 5-100 characters

#### Business Logic
- Returns success even if email doesn't exist (security measure)
- OTP expires in 10 minutes
- Sends email with 6-digit OTP

---

### 4. RESET PASSWORD
**Endpoint**: `POST /api/auth/reset-password`  
**Authentication**: None required  
**Purpose**: Reset password using OTP received via email

#### Request
```json
{
  "email": "user@example.com",
  "otp": "123456",
  "newPassword": "NewPassword123!"
}
```

#### Success Response (200)
```json
{
  "message": "Password has been reset successfully. You can now log in with your new password",
  "data": {
    "email": "user@example.com"
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Error Responses
**400 - Invalid OTP**
```json
{
  "message": "Invalid or expired OTP",
  "errors": ["The OTP is invalid or has expired. Please request a new one"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**404 - User Not Found**
```json
{
  "message": "User with this email does not exist",
  "errors": ["No account found with this email address"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Validation Rules
- **Email**: Required, valid email format, 5-100 characters
- **OTP**: Required, exactly 6 digits
- **NewPassword**: Required, 8-100 characters, complex password requirements

#### Business Logic
- Automatically clears the `mustChangePassword` flag after successful password reset
- User can log in normally after password reset

---

## 👥 USER MANAGEMENT ENDPOINTS

### 5. LIST USERS
**Endpoint**: `GET /api/users?page=1&pageSize=10`  
**Authentication**: Required (Admin only)  
**Purpose**: Retrieve paginated list of active users

#### Request Parameters
- **page** (optional): Page number (default: 1)
- **pageSize** (optional): Items per page (default: 10)

#### Success Response (200)
```json
{
  "data": [
    {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "name": "John Doe",
      "email": "john@example.com",
      "role": "User",
      "createdAt": "2024-01-15T10:30:00Z",
      "isActive": true
    }
  ],
  "pagination": {
    "currentPage": 1,
    "totalPages": 5,
    "totalUsers": 45
  }
}
```

#### Business Logic
- Only shows active users (isActive = true)
- Requires Admin role
- Supports pagination

---

### 6. INVITE USER
**Endpoint**: `POST /api/users`  
**Authentication**: Required (Admin only)  
**Purpose**: Create new user and send welcome email with temporary password

#### Request
```json
{
  "name": "Jane Smith",
  "email": "jane@example.com",
  "role": "User"
}
```

#### Success Response (201)
```json
{
  "message": "User invited successfully. Temporary password has been sent via email",
  "data": {
    "id": "123e4567-e89b-12d3-a456-426614174001",
    "name": "Jane Smith",
    "email": "jane@example.com",
    "role": "User",
    "createdAt": "2024-01-15T10:30:00Z",
    "temporaryPassword": "Abc123!@#xyz"
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Error Responses
**409 - User Already Exists**
```json
{
  "message": "User with that email already exists",
  "errors": ["A user with this email address is already registered"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**400 - Invalid Role**
```json
{
  "message": "Invalid role specified",
  "errors": ["Role 'InvalidRole' does not exist."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Validation Rules
- **Name**: Required, 2-50 characters, letters and spaces only
- **Email**: Required, valid email format, must be unique
- **Role**: Required, must be "Admin" or "User"

#### Business Logic
- Creates user with randomly generated secure password
- Sets `mustChangePassword = true` to force password change on first login
- User is immediately active and can log in with the temporary password
- Sends welcome email with login credentials and instructions to change password
- No OTP system required - user can log in immediately

---

### 7. DELETE USER
**Endpoint**: `DELETE /api/users/{userId}`  
**Authentication**: Required (Admin only)  
**Purpose**: Soft delete user (mark as inactive)

#### Success Response (204)
No content

#### Error Responses
**401 - Invalid Token**
```json
{
  "message": "Authorization failed",
  "errors": ["Invalid or missing authentication token. Please log in again."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**400 - Cannot Delete Self**
```json
{
  "message": "Cannot delete own account",
  "errors": ["Administrators are not allowed to delete their own accounts."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**404 - User Not Found**
```json
{
  "message": "User not found",
  "errors": ["The specified user does not exist"],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

#### Business Logic
- Soft delete: sets `isActive = false`
- Admin cannot delete their own account
- Deleted users won't appear in user list

---

## 🔧 UTILITY ENDPOINTS

### 8. HEALTH CHECK
**Endpoint**: `GET /health`  
**Authentication**: None required  
**Purpose**: Check API health status

#### Success Response (200)
```json
{
  "status": "healthy",
  "timestamp": "2024-01-15T10:30:00Z",
  "version": "1.0.0",
  "details": {
    "environment": "Production",
    "machine": "api-server-01",
    "processId": 1234
  }
}
```

---

### 9. VALIDATE EMAIL
**Endpoint**: `POST /api/validate/email`  
**Authentication**: None required  
**Purpose**: Real-time email format validation

#### Request
```json
{
  "email": "test@example.com"
}
```

#### Success Response (200)
```json
{
  "isValid": true,
  "errors": [],
  "field": "email"
}
```

#### Invalid Email Response (200)
```json
{
  "isValid": false,
  "errors": ["Invalid email format"],
  "field": "email"
}
```

---

### 10. VALIDATE PASSWORD
**Endpoint**: `POST /api/validate/password`  
**Authentication**: None required  
**Purpose**: Real-time password strength validation

#### Request
```json
{
  "password": "MyPassword123!"
}
```

#### Success Response (200)
```json
{
  "isValid": true,
  "errors": [],
  "field": "password"
}
```

#### Weak Password Response (200)
```json
{
  "isValid": false,
  "errors": ["Password must contain at least one uppercase letter"],
  "field": "password"
}
```

---

## ❌ ERROR HANDLING

### HTTP Status Codes Used
- **200**: Success
- **201**: Created (new resource)
- **204**: No Content (successful deletion)
- **400**: Bad Request (validation errors)
- **401**: Unauthorized (authentication failure)
- **403**: Forbidden (insufficient permissions)
- **404**: Not Found (resource doesn't exist)
- **409**: Conflict (duplicate resource)
- **500**: Internal Server Error

### JWT Authentication Errors
**401 - Invalid Token**
```json
{
  "message": "Invalid token",
  "errors": ["The provided authentication token is invalid or malformed."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**401 - Expired Token**
```json
{
  "message": "Token expired",
  "errors": ["Your authentication token has expired. Please log in again."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**401 - Missing Token**
```json
{
  "message": "Missing token",
  "errors": ["Authentication token is required. Please include a valid Bearer token in the Authorization header."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

**403 - Insufficient Permissions**
```json
{
  "message": "Access forbidden",
  "errors": ["You do not have the required role or permissions to access this resource."],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### Validation Error Example
```json
{
  "message": "Validation failed",
  "errors": [
    "Email is required",
    "Password must be at least 8 characters long",
    "Name can only contain letters and spaces"
  ],
  "timestamp": "2024-01-15T10:30:00Z"
}
```

---

## 🔧 INTEGRATION EXAMPLES

### 1. Complete User Registration Flow (Admin creates user)

```javascript
// Step 1: Admin creates user
const createUserResponse = await fetch('/api/users', {
  method: 'POST',
  headers: {
    'Authorization': 'Bearer ' + adminToken,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    name: 'John Doe',
    email: 'john@example.com',
    role: 'User'
  })
});

// Response includes temporary password
const result = await createUserResponse.json();
console.log('Temporary password:', result.data.temporaryPassword);

// Step 2: User logs in with temporary password
const loginResponse = await fetch('/api/auth/login', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    email: 'john@example.com',
    password: result.data.temporaryPassword
  })
});

const loginResult = await loginResponse.json();

// Step 3: Check if password change is required
if (loginResult.data.user.mustChangePassword) {
  // UI should redirect to change password screen
  const changePasswordResponse = await fetch('/api/auth/change-password', {
    method: 'POST',
    headers: {
      'Authorization': 'Bearer ' + loginResult.data.token,
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({
      currentPassword: result.data.temporaryPassword,
      newPassword: 'MyNewSecurePassword123!'
    })
  });
}
```

### 2. Login Flow with Password Change Check

```javascript
// Step 1: User login
const loginResponse = await fetch('/api/auth/login', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    email: 'user@example.com',
    password: 'userPassword'
  })
});

const loginResult = await loginResponse.json();

// Step 2: Check login result and handle password change requirement
if (loginResponse.ok) {
  if (loginResult.data.user.mustChangePassword) {
    // Force user to change password
    showChangePasswordModal(loginResult.data.token);
  } else {
    // Normal login - proceed to dashboard
    redirectToDashboard(loginResult.data.token);
  }
} else {
  // Handle login error
  showError(loginResult.errors.join(', '));
}

function showChangePasswordModal(token) {
  // UI implementation to show password change form
  // User cannot proceed until password is changed
}
```

### 3. Password Reset Flow

```javascript
// Step 1: Request password reset
const forgotResponse = await fetch('/api/auth/forgot-password', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    email: 'user@example.com'
  })
});

// Step 2: Reset password with OTP
const resetResponse = await fetch('/api/auth/reset-password', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    email: 'user@example.com',
    otp: '789012', // From email
    newPassword: 'NewSecurePass123!'
  })
});
```

### 4. Error Handling Pattern

```javascript
async function handleApiCall(url, options) {
  try {
    const response = await fetch(url, options);
    const data = await response.json();
    
    if (!response.ok) {
      // Handle specific error cases
      switch (response.status) {
        case 401:
          // Token expired or invalid credentials
          if (data.message === "Token expired") {
            // Redirect to login
            window.location.href = '/login';
          } else {
            // Show authentication error
            showError(data.errors.join(', '));
          }
          break;
        case 400:
          // Validation errors
          showValidationErrors(data.errors);
          break;
        case 403:
          // Insufficient permissions
          showError("You don't have permission to perform this action");
          break;
        default:
          showError(data.message || 'An unexpected error occurred');
      }
      return null;
    }
    
    return data;
  } catch (error) {
    console.error('API call failed:', error);
    showError('Network error. Please check your connection.');
    return null;
  }
}
```

---

## 📝 NOTES FOR AI AGENTS

### Password Requirements
- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one digit
- At least one special character (@$!%*?&)

### Email Format Rules
- Valid email format (RFC compliant)
- 5-100 characters
- Case insensitive (stored as lowercase)
- Must be unique in system

### Security Considerations
- All passwords are BCrypt hashed
- JWT tokens expire in 1 hour
- OTP codes are 6 digits, numeric only (for password reset only)
- Rate limiting applied through middleware
- CORS configured for specific origins
- Users created by Admin must change their password on first login

### Admin vs User Permissions
- **Admin**: Can create, list, and delete users
- **User**: Can only access their own data and change their own password

### User Creation Process (Updated)
- **No OTP system for new users**: Users receive a temporary password directly
- **Immediate access**: Users can log in immediately with the temporary password
- **Forced password change**: New users must change their password on first login
- **Email notification**: Welcome email contains login credentials and setup instructions
- **UI Integration**: Check `mustChangePassword` flag in login response to force password change

### First-Time User Flow
1. **Admin creates user** → User receives temporary password via email
2. **User logs in** → System responds with `mustChangePassword: true`
3. **UI forces password change** → User must change password before accessing system
4. **Password changed** → User can access full system functionality

This documentation provides complete API contract information for AI agents to successfully integrate with the Smart Proposals API system, including the new mandatory password change functionality for first-time users.