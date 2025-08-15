using System.Linq;
using Microsoft.EntityFrameworkCore;
using A8Etapa3.Api.Data;
using A8Etapa3.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// EF Core + Azure SQL
builder.Services.AddDbContext<AppDb>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger + CORS
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(p => p.AddDefaultPolicy(b =>
    b.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();

// Migraciones al iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    db.Database.Migrate();
}

// CRUD Solicitudes
app.MapGet("/api/solicitudes", async (AppDb db) =>
    await db.Solicitudes.AsNoTracking()
        .OrderByDescending(s => s.FechaRegistro)
        .ToListAsync());

app.MapGet("/api/solicitudes/{id:guid}", async (Guid id, AppDb db) =>
    await db.Solicitudes.FindAsync(id) is Solicitud s ? Results.Ok(s) : Results.NotFound());

app.MapPost("/api/solicitudes", async (Solicitud s, AppDb db) =>
{
    s.Id = Guid.NewGuid();
    s.FechaRegistro = DateTime.UtcNow;
    db.Solicitudes.Add(s);
    await db.SaveChangesAsync();
    return Results.Created($"/api/solicitudes/{s.Id}", s);
});

app.MapPut("/api/solicitudes/{id:guid}", async (Guid id, Solicitud input, AppDb db) =>
{
    var s = await db.Solicitudes.FindAsync(id);
    if (s is null) return Results.NotFound();

    s.Nombre = input.Nombre;
    s.Curp = input.Curp;
    s.Nss = input.Nss;
    s.Comentarios = input.Comentarios;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/solicitudes/{id:guid}", async (Guid id, AppDb db) =>
{
    var s = await db.Solicitudes.FindAsync(id);
    if (s is null) return Results.NotFound();

    db.Solicitudes.Remove(s);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
