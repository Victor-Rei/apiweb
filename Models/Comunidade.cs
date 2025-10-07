using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace DBheartzAPI.Models
{
    [Table("comunidade")]
    public class Comunidade
    {
        [Key]
        public int CodComunidade { get; set; }
        public int CodFunc { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
         public string Foto { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}

