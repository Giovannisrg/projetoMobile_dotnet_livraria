using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoMobileNovo.Models
{
    public class Autores
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Pseudonimo { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;
    }
}
