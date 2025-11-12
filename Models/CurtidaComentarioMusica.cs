using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class CurtidaComentarioMusica
    {
        [Key]
        public int CodComentarioMusica { get; set; }
        public int CodUsuario { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
