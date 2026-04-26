using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoMobileNovo.Models
{
    public class Livros
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int AnoPublicacao { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;

        public string IdEditora { get; set; }
        public string IdAutor {  get; set; }
    }
}
