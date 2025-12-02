using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedCategoriesAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return; // Database has been seeded
        }

        var categories = new[]
        {
            new Category { Name = "Mantenimiento", Description = "Incidencias relacionadas con mantenimiento general", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Name = "TI", Description = "Incidencias relacionadas con tecnología de la información", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Name = "Red", Description = "Incidencias relacionadas con red e infraestructura", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Name = "Seguridad", Description = "Incidencias relacionadas con seguridad", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Name = "Hardware", Description = "Incidencias relacionadas con equipos y hardware", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Name = "Software", Description = "Incidencias relacionadas con aplicaciones y software", IsActive = true, CreatedAt = DateTime.UtcNow }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }
}

