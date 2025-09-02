using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class MensagemMural
    {
        [Key]
        public int CodMensagemMural { get; set; }
        public int CodMural { get; set; }
        public string Conteudo { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
