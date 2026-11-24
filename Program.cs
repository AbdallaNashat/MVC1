using MVC1.Middlewares;

namespace MVC1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            //used to add built-in services to the application
            builder.Services.AddControllersWithViews();
            //builder.Services.AddRazorPages();
            //builder.Services.AddControllers

            var app = builder.Build();

            // Add Middleware 


            // Custom Middleware 

            app.Use(async(context , next) =>
            {
                Console.WriteLine("Hello");
                await next.Invoke(context);
                Console.WriteLine("Bye");
            });
            app.UseMiddleware<RequestTimeMiddleware>();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
