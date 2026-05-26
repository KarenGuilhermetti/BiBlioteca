using biblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace biblioteca.EndPoint
{
    public static class EPBibliotecaUsuario
    {
        public static void MapUsuarioEndpoints(this WebApplication app)
        {
            app.MapGet("/usuarios", async (BibliotecaContext db) =>
            {
                return Results.Ok(await db.Usuarios.ToListAsync());
            });

            app.MapGet("/usuarios/{id:int}", async (int id, BibliotecaContext db) =>
            {
                var usuario = await db.Usuarios.FindAsync(id);
                return usuario is not null ? Results.Ok(usuario) : Results.NotFound("Usuário não encontrado.");
            });

            app.MapPost("/usuarios", async (Usuario novoUsuario, BibliotecaContext db) =>
            {
                db.Usuarios.Add(novoUsuario);
                await db.SaveChangesAsync();
                return Results.Created($"/usuarios/{novoUsuario.Id}", novoUsuario);
            });
        }
    }
}