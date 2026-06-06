using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;

namespace LoginConventionalMiddlware
{
    public class LoginConventionalMiddleware
    {
        private readonly RequestDelegate _next;

        public LoginConventionalMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Method == "POST")
            {
                
                StreamReader reader = new StreamReader(context.Request.Body);
                string body = await reader.ReadToEndAsync();
                Dictionary<string, StringValues> queryDict =
                    QueryHelpers.ParseQuery(body);

                if (context.Request.Path == "/")
                {
                    if (queryDict.ContainsKey("email") &&
                        queryDict.ContainsKey("password"))
                    {
                        if (queryDict["email"] == "admin@example.com" &&
                            queryDict["password"] == "admin1234")
                        {
                            context.Response.StatusCode = 200;
                            await context.Response.WriteAsync("Successful login");
                        }
                        else if (queryDict["email"] != "admin@example.com")
                        {
                            context.Response.StatusCode = 400;
                            await context.Response.WriteAsync("Invalid login");
                        }
                        else if (queryDict["password"] != "admin1234")
                        {
                            context.Response.StatusCode = 400;
                            await context.Response.WriteAsync("Invalid login");
                        }
                    }
                    else if (!queryDict.ContainsKey("email") &&
                             !queryDict.ContainsKey("password"))
                    {
                        context.Response.StatusCode = 400;
                        await context.Response.WriteAsync(
                            "Invalid input for password\nInvalid input for email");
                    }
                    else if (!queryDict.ContainsKey("password"))
                    {
                        context.Response.StatusCode = 400;
                        await context.Response.WriteAsync(
                            "Invalid input for password");
                    }
                    else if (!queryDict.ContainsKey("email"))
                    {
                        context.Response.StatusCode = 400;
                        await context.Response.WriteAsync(
                            "Invalid input for email");
                    }
                    else
                    {
                        await context.Response.WriteAsync("No response");
                    }

                    return; // only one return here
                }
            }

            await _next(context);
        }




    }

    public static class ExtentionMethodForLogin
    {
        public static IApplicationBuilder UseLoginConventionalMiddleware(
            this IApplicationBuilder app)
        {
            return app.UseMiddleware<LoginConventionalMiddleware>();


        }
    }
}




