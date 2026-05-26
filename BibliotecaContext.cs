using biblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace biblioteca
{
    public class BibliotecaContext : DbContext
    {
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlite("Data Source=biblioteca.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nome = "Ficção Científica", Descricao = "Livros de ficção espacial e tecnológica" }
            ); 

            modelBuilder.Entity<Autor>().HasData(
                new Autor { Id = 1, Nome = "Isaac Asimov", Nacionalidade = "Americana" }
            );

            modelBuilder.Entity<Livro>().HasData(
                new Livro { Id = 1, Titulo = "Fundação", AnoPublicacao = 1951, ISBN = "9788525052247", AutorId = 1, CategoriaId = 1 }
            );
        }
    }
}