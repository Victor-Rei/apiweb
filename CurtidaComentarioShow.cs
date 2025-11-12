using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class CurtidaComentarioShow
    {
        [Key]
        public int CodComentarioShow { get; set; }
        public int CodUsuario { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
