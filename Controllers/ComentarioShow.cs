using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class ComentarioShow
    {
        [Key]
        public int CodComentarioShow { get; set; }
        public int CodShow { get; set; }
        public int CodUsuario { get; set; }
        public string Conteudo { get; set; }
        public int Avaliacao { get; set; }
        public DateOnly DataCriacao { get; set; }

    }
}
