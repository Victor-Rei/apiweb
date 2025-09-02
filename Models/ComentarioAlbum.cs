using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class ComentarioAlbum
    {
        [Key]
        public int CodComentarioAlbum { get; set; }
        public int CodAlbum { get; set; }
        public int CodUsuario { get; set; }
        public string Conteudo { get; set; }
        public decimal Avaliacao { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
