using Humanizer;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DBheartzAPI.Models
{
    public class Album
    {
        [Key]
        public int CodAlbum { get; set; }
        public int CodArtista { get; set; }
        public string Nome { get; set; }
        public string Foto { get; set; }
        public string Descricao { get; set; }
         [Column("genero_musical")]
        public string GeneroMusical { get; set; }
        public decimal Avaliacao { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}


