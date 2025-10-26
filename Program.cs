using Microsoft.EntityFrameworkCore;
using Plateform_Coaching.DATA;

namespace Plateform_Coaching
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Ajouter les services à l'application
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllersWithViews();

            // Ajouter les services pour la gestion des sessions
            builder.Services.AddDistributedMemoryCache(); // Cache en mémoire pour la session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Délai d'inactivité avant expiration
                options.Cookie.HttpOnly = true; // Sécurise le cookie
                options.Cookie.IsEssential = true; // Nécessaire pour le fonctionnement de la session
            });

            var app = builder.Build();

            // Appelle SeedData pour initialiser les données
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    SeedData.Initialize(services);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de l'initialisation de la base : {ex.Message}");
                }
            }

            // Configure le pipeline de traitement des requêtes HTTP
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Ajouter la gestion des sessions au pipeline
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
