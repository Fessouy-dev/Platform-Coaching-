using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Plateform_Coaching.DATA;
using Plateform_Coaching.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

        // Vérifie si la table contient déjà des données
        if (!context.Packs.Any())
        {
            context.Packs.AddRange(
                new Pack { Nom = "Pack Standard", Type = TypeDePack.Standard, Prix = 99.99f },
                new Pack { Nom = "Pack Premium", Type = TypeDePack.Premium, Prix = 199.99f },
                new Pack { Nom = "Pack VIP", Type = TypeDePack.VIP, Prix = 299.99f }
            );
            context.SaveChanges();
        }
    }
}
