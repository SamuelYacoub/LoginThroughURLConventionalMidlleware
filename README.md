# LoginConventionalMiddleware (.NET ASP.NET Core)

## Overview

This project implements a custom ASP.NET Core middleware that performs simple login validation inside the HTTP request pipeline¹. It intercepts incoming requests before they reach endpoints and processes only POST requests sent to the root path `/`².

The middleware uses low-level request handling through `HttpContext` and manual body parsing instead of model binding³.

