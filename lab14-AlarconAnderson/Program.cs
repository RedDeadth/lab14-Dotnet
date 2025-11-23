using Microsoft.EntityFrameworkCore;
using lab14_AlarconAnderson.Data;
using lab14_AlarconAnderson.Models;
using lab14_AlarconAnderson.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Configurar PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "API de Notas", Version = "v1" });
});

var app = builder.Build();

// Configurar Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Notas v1"));
}

app.UseHttpsRedirection();

// CRUD Endpoints

// GET: Obtener todas las notas
app.MapGet("/api/notas", async (AppDbContext db) =>
{
    return Results.Ok(await db.Notas.ToListAsync());
})
.WithName("GetNotas")
.WithTags("Notas")
.Produces<List<Nota>>(200);

// GET: Obtener una nota por ID
app.MapGet("/api/notas/{id}", async (int id, AppDbContext db) =>
{
    var nota = await db.Notas.FindAsync(id);
    return nota is not null ? Results.Ok(nota) : Results.NotFound(new { mensaje = "Nota no encontrada" });
})
.WithName("GetNotaById")
.WithTags("Notas")
.Produces<Nota>(200)
.Produces(404);

// POST: Crear una nueva nota
app.MapPost("/api/notas", async (NotaCreateDto notaDto, AppDbContext db) =>
{
    var nota = new Nota
    {
        Titulo = notaDto.Titulo,
        Contenido = notaDto.Contenido,
        FechaCreacion = DateTime.UtcNow,
        FechaModificacion = DateTime.UtcNow
    };

    db.Notas.Add(nota);
    await db.SaveChangesAsync();

    return Results.Created($"/api/notas/{nota.Id}", nota);
})
.WithName("CreateNota")
.WithTags("Notas")
.Produces<Nota>(201);

// PUT: Actualizar una nota existente
app.MapPut("/api/notas/{id}", async (int id, NotaUpdateDto notaDto, AppDbContext db) =>
{
    var nota = await db.Notas.FindAsync(id);
    
    if (nota is null)
        return Results.NotFound(new { mensaje = "Nota no encontrada" });

    nota.Titulo = notaDto.Titulo;
    nota.Contenido = notaDto.Contenido;
    nota.FechaModificacion = DateTime.UtcNow;

    await db.SaveChangesAsync();

    return Results.Ok(nota);
})
.WithName("UpdateNota")
.WithTags("Notas")
.Produces<Nota>(200)
.Produces(404);

// DELETE: Eliminar una nota
app.MapDelete("/api/notas/{id}", async (int id, AppDbContext db) =>
{
    var nota = await db.Notas.FindAsync(id);
    
    if (nota is null)
        return Results.NotFound(new { mensaje = "Nota no encontrada" });

    db.Notas.Remove(nota);
    await db.SaveChangesAsync();

    return Results.Ok(new { mensaje = "Nota eliminada correctamente" });
})
.WithName("DeleteNota")
.WithTags("Notas")
.Produces(200)
.Produces(404);

app.Run();