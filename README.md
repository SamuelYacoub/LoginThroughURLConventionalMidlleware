\# LoginConventionalMiddleware (ASP.NET Core)



\## Overview  

This project defines a custom middleware in :contentReference\[oaicite:0]{index=0} that intercepts HTTP requests inside the pipeline¹. It processes only POST requests to `/`, reads raw body data, and validates simple login credentials before passing control further².



\---



\## Core Behavior  

The middleware checks request method and path, then reads request body using a stream reader³. The input is parsed using query-style parsing into key-value pairs⁴. It validates:



\- email = admin@example.com  

\- password = admin1234  



If valid → HTTP 200 response. Otherwise → HTTP 400 with error messages¹².



\---



\## Processing Flow  

1\. Intercept request via `InvokeAsync(HttpContext)`¹  

2\. Check POST method and route `/`²  

3\. Read request body via `StreamReader`³  

4\. Parse body using `QueryHelpers.ParseQuery`⁴  

5\. Validate credentials using conditional checks²  

6\. Write response and stop pipeline using `return`¹  



\---



\## Extension Registration  

Middleware is registered using an extension method over :contentReference\[oaicite:1]{index=1} pattern⁵:



```csharp

app.UseLoginConventionalMiddleware();

