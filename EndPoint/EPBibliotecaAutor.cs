using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaAutor
    {
        public static void MapAutorEndpoints(this WebApplication app)
        {
            app.MapGet("/autores", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Autores.ToListAsync());
            });

            app.MapPost("/autores", async (Autor novoAutor, BibliotecaContext db) =>
            {
                db.Autores.Add(novoAutor);
                await db.SaveChangesAsync();
                return Results.Created($"/autores/{novoAutor.Id}", novoAutor);
            });
        }
    }
}