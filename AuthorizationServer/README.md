# AuthorizationServer

AuthorizationServer acts as both

- OAuth 2.0 Authorization Server
- OpenID Connect Provider (Identity Provider)

It authenticates users and issues OAuth tokens.

---

# Responsibilities

- User Login
- User Authentication
- Authorization Endpoint
- Token Endpoint
- Authorization Code generation
- Access Token generation
- ID Token generation

---

# Main Components

## ASP.NET Identity

Responsible for authenticating users.

```
User
   │
Login
   ▼
Identity Cookie
```

---

## OpenIddict

Responsible for implementing OAuth 2.0 and OpenID Connect.

Endpoints:

```
/connect/authorize
/connect/token
```

---

# OAuth Flow

```
User
   │
Login
   ▼
Identity Cookie
   │
   ▼
Authorization Request
   │
   ▼
Authorization Code
   │
   ▼
Access Token
```

---

# Important Configuration

## Registered Scopes

- openid
- profile
- resource_api

## Allowed Grant Type

Authorization Code

## Registered Client

```
mvc-client
```

---

# Controllers

## AccountController

Responsible for user login.

---

## AuthorizationController

Responsible for OAuth Authorization Code Flow.

Creates ClaimsPrincipal and issues Authorization Codes.

---

# Result

Produces

- Authorization Code
- Access Token
- ID Token