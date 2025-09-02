using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBheartzAPI.Models
{
    [Table("usuario")]
    public class Usuario
    {
        private string _fone;
        [Key]
        public int CodUsuario { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public char Sexo { get; set; }
        public int Ponto { get; set; }
        public string Foto { get; set; }
        public string Fone
        {
            get => _fone;
            set => _fone = formatarFone(value);
        }
        public DateOnly DataNascimento { get; set; }
        public string Codigo { get; set; }
        public DateOnly DataCriacao { get; set; }
        public byte[] Senha { get; set; }

        private string formatarFone (string fone)
        {
            return Convert.ToUInt64(fone).ToString(@"(00) 00000-0000");
        }
    }
}
