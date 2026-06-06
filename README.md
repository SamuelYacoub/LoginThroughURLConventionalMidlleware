# LoginConventionalMiddleware (.NET ASP.NET Core)

## Overview

This project implements a custom ASP.NET Core middleware that performs simple login validation inside the HTTP request pipeline¹. It intercepts incoming requests before they reach endpoints and processes only POST requests sent to the root path `/`².

The middleware uses low-level request handling through `HttpContext` and manual body parsing instead of model binding³.

---

## Middleware Purpose

The main purpose is to demonstrate how request pipeline interception works in :contentReference[oaicite:0]{index=0} and how authentication logic can be implemented manually¹.

It shows:
- Request interception
- Body reading
- Key-value parsing
- Conditional authentication logic

---

## Authentication Rules

The middleware validates credentials against fixed values:

- Email: `admin@example.com`
- Password: `admin1234`

Validation outcomes follow strict conditions:

1. Correct credentials → HTTP 200 OK (Successful login)¹  
2. Wrong email or password → HTTP 400 (Invalid login)²  
3. Missing fields → HTTP 400 with specific error message³  

---

## Request Processing Flow

### 1. Request Filtering
Only POST requests are processed:

```csharp
if (context.Request.Method == "POST")