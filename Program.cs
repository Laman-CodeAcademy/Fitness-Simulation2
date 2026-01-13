using Fitness_Simulation.Context;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Simulation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });

            //builder.Services

            var app = builder.Build();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            app.MapDefaultControllerRoute();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");


            app.Run();
        }
    }
}
