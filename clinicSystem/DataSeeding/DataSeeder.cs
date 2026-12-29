using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using clinicSystem.entity;
using Data;
using entity;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Serialization;

namespace clinicSystem.DataSeeding
{
    public static class DataSeeder
    {
        public static async Task seedAsync(ClinicDbContext _context, string filePath, ILogger logger, CancellationToken ct = default)
        {
            if (!await _context.clinics.AnyAsync(ct))
            {

                var clinics = LoadFromJson<Clinic>(filePath, "clinics.json");
                _context.clinics.AddRange(clinics);
                logger.LogInformation($"Seeded {clinics.Count} clinics");

            }
            if (!await _context.doctors.AnyAsync(ct))
            {

                var doctors = LoadFromJson<Doctor>(filePath, "doctors.json");
                _context.doctors.AddRange(doctors);
                logger.LogInformation($"Seeded {doctors.Count} clinics");

            }

            if (_context.ChangeTracker.HasChanges())
            {
                await _context.SaveChangesAsync(ct);
            }
        }

        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed file not found: {filePath}");
            }

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];

        }
    }
}