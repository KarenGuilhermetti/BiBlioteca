using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaLivro
    {
        public static void MapLivroEndpoints(this WebApplication app)
        {
            app.MapGet("/livros", async (BibliotecaContext db) =>
            {
                var livros = await db.Livros
                    .Include(l => l.Autor)
                    .Include(l => l.Categoria)
                    .ToListAsync();
                return Results.Ok(livros);
            });

            app.MapPost("/livros", async (Livro novoLivro, BibliotecaContext db) =>
            {
                db.Livros.Add(novoLivro);
                await db.SaveChangesAsync();
                return Results.Created($"/livros/{novoLivro.Id}", novoLivro);
            });
        }
    }
}