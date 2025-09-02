using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class Show
    {
        [Key]
        public int CodShow { get; set; }
        public string Nome { get; set; }
        public string Local { get; set; }
        public string Horario { get; set; }
        public string Descricao { get; set; }
        public DateOnly DataCriacao { get; set; }
        public DateOnly DataShow { get; set; }
        public string Foto { get; set; }
    }
}
