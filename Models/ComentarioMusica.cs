using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class ComentarioMusica
    {
        [Key]
        public int CodComentarioMusica { get; set; }
        public int CodMusica { get; set; }
        public int CodUsuario { get; set; }
        public string Conteudo { get; set; }
        public decimal Avaliacao { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
