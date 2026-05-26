using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaCategoria
    {
        public static void MapCategoriaEndpoints(this WebApplication app)
        {
            app.MapGet("/categorias", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Categorias.ToListAsync());
            });

            app.MapPost("/categorias", async (Categoria novaCategoria, BibliotecaContext db) =>
            {
                db.Categorias.Add(novaCategoria);
                await db.SaveChangesAsync();
                return Results.Created($"/categorias/{novaCategoria.Id}", novaCategoria);
            });
        }
    }
}