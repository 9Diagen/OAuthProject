# OAuthServiceApi

OAuthServiceApi is the OAuth Client.

It starts the OAuth Authorization Code Flow and consumes the protected API.

---

# Responsibilities

- Redirect users to Authorization Server
- Exchange Authorization Code for tokens
- Store tokens
- Call ResourceApi

---

# Authentication

Authentication is configured using:

- Cookie Authentication
- OpenID Connect

```
Cookie
   │
   ▼
OpenID Connect
```

---

# OAuth Flow

```
User

▼

Protected Page

▼

Redirect to Authorization Server

▼

Authorization Code

▼

Access Token

▼

ResourceApi
```

---

# Stored Tokens

The application stores:

- Access Token
- ID Token

using

```
SaveTokens = true
```

Tokens can later be retrieved via

```
GetTokenAsync("access_token")
```

---

# ResourceApi Communication

```
Authorization:
Bearer access_token
```

The API validates the JWT before returning data.