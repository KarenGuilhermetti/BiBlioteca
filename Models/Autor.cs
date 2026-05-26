using System;
using System.Collections.Generic;
using System.Text.Json.Serialization; 

namespace biblioteca.Models
{
    public class Autor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Nacionalidade { get; set; }
        public DateTime? DataNascimento { get; set; }

        [JsonIgnore] 
        public virtual ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}