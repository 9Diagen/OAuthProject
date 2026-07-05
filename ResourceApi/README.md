# ResourceApi

ResourceApi is the protected Resource Server.

It exposes secured endpoints protected with JWT Bearer Authentication.

---

# Responsibilities

- Validate Access Tokens
- Protect API endpoints
- Return secure resources

---

# Authentication

JWT Bearer Authentication

```
Bearer Token
        │
        ▼
JWT Validation
        │
        ▼
ClaimsPrincipal
```

---

# Validation

The API validates:

- JWT Signature
- Issuer
- Audience
- Expiration Time

Only valid Access Tokens are accepted.

---

# Protected Endpoint

```
GET /api/get-secure-data
```

Requires

```
Authorization: Bearer <access_token>
```

---

# Flow

```
OAuth Client
      │
Bearer Access Token
      ▼
ResourceApi
      │
JWT Validation
      ▼
Secure Data
```

---

# Result

Returns

```json
{
    "value": "SecureData"
}
```