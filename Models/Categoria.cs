using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace biblioteca.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }

        [JsonIgnore] 
        public virtual ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}