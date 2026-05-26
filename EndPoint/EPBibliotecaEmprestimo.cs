using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaEmprestimo
    {
        public static void MapEmprestimoEndpoints(this WebApplication app)
        {
            app.MapGet("/emprestimos", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Emprestimos.Include(e => e.Livro).Include(e => e.Usuario).ToListAsync());
            });

            app.MapPost("/emprestimos", async (Emprestimo novoEmprestimo, BibliotecaContext db) =>
            {
                db.Emprestimos.Add(novoEmprestimo);
                await db.SaveChangesAsync();
                return Results.Created($"/emprestimos/{novoEmprestimo.Id}", novoEmprestimo);
            });
        }
    }
}