# OAuth 2.0 Authorization Code Flow + OpenID Connect Demo

A demonstration project showing how OAuth 2.0 Authorization Code Flow and OpenID Connect (OIDC) work using ASP.NET Core, ASP.NET Identity and OpenIddict.

The solution consists of three independent applications that communicate with each other during the authentication and authorization process.

## Projects

| Project | Description |
|----------|-------------|
| AuthorizationServer | OAuth 2.0 Authorization Server + OpenID Provider |
| OAuthServiceApi | OAuth Client (MVC Application) |
| ResourceApi | Protected Resource Server |

---

# Architecture

```
               Browser
                  │
                  ▼
        OAuthServiceApi
        (OAuth Client)
                  │
                  │ Authorization Request
                  ▼
      AuthorizationServer
 (Authorization Server + OIDC)
                  │
                  │ Access Token
                  ▼
           ResourceApi
        (Protected API)
```

# Authentication Flow

1. User opens the protected MVC page.
2. MVC client redirects the user to the Authorization Server.
3. User signs in.
4. Authorization Server issues an Authorization Code.
5. MVC client exchanges the code for tokens.
6. MVC client stores the tokens inside the authentication cookie.
7. MVC client sends the Access Token to ResourceApi.
8. ResourceApi validates the JWT and returns protected data.

---

# Token Types

## Access Token

Used to access ResourceApi.

```
OAuth Client
      │
Bearer Access Token
      ▼
ResourceApi
```

---

## ID Token

Used only by the OAuth client to identify the authenticated user.

It is **not** intended to be sent to ResourceApi.

---

# Projects Overview

## AuthorizationServer

Responsible for:

- User authentication
- Authorization Code generation
- Access Token generation
- ID Token generation
- OAuth client validation

---

## OAuthServiceApi

Responsible for:

- Starting OAuth Flow
- Receiving Authorization Code
- Exchanging Code for Tokens
- Calling ResourceApi

---

## ResourceApi

Responsible for:

- JWT validation
- Protecting API endpoints
- Returning secure resources

---

# Running the solution

Start the projects in the following order:

1. AuthorizationServer
2. ResourceApi
3. OAuthServiceApi

Navigate to

```
http://localhost:5098/secure
```

The complete OAuth 2.0 Authorization Code Flow will be executed automatically.

---

# Learning Goals

This project demonstrates:

- OAuth 2.0 Authorization Code Flow
- OpenID Connect
- ASP.NET Identity integration
- OpenIddict configuration
- JWT Bearer Authentication
- Resource Server validation
- Client authentication
- Claims and scopes
- Access Token vs ID Token