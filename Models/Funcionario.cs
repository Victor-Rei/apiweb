using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBheartzAPI.Models
{
    [Table("funcionario")]
    public class Funcionario
    {
        [Key]
        public int Codfunc { get; set; }
        public string Nome { get; set; }
        public byte[] Senha { get; set; }
        public DateOnly Datacriacao { get; set; }
    }
}
