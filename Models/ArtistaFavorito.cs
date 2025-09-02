

using System.ComponentModel.DataAnnotations.Schema;

namespace DBheartzAPI.Models
{
    [Table("artista_favorito")]
    public class ArtistaFavorito
    {
        public int CodArtista { get; set; }
        public int CodUsuario { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
