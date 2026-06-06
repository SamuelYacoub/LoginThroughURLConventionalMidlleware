namespace LoginConventionalMiddlware
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.UseLoginConventionalMiddleware();



            app.Run(async(HttpContext context) =>
            {

            });

            app.Run();
        }
    }
}
