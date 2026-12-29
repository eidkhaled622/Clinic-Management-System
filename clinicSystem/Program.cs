using AutoMapper.Configuration;
using clinicSystem;
using clinicSystem.Profiles;
using clinicSystem.reposatories.Base;
using clinicSystem.reposatories.Classes;
using clinicSystem.Services.Classes;
using clinicSystem.Services.interfaces;
using Data;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericClass<>), typeof(GenericClass<>));
builder.Services.AddScoped<IDoctorRepo, DoctorRepo>();

builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorInterface, DoctorService>();

builder.Services.AddAutoMapper(config =>
{
    config.AddProfile<MappingProfile>();
});

var app = builder.Build();

await app.MigrateAndSeedAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
