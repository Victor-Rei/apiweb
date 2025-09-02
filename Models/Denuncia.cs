using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    [Table("denuncia")]
    public class Denuncia
    {
        [Key]
        public int Codenuncia { get; set; }
        public int Codenunciante { get; set; }
        public int Codenunciado { get; set; }
        public string TipoDenuncia { get; set; }
        public string TipoDenunciante { get; set; }
        public string TipoDenunciado { get; set; }
        public string Descricao { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
