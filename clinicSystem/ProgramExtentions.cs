using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.DataSeeding;
using Data;
using entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace clinicSystem
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingMigration = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendingMigration.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigration.Count} pending migration");
                await dbContext.Database.MigrateAsync();
            }

            var filePath = Path.Combine(app.Environment.ContentRootPath, "DataSeeds");
            await DataSeeder.seedAsync(dbContext, filePath, logger);
        }
    }
}