using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class Mural
    {
        [Key]
        public int CodMural { get; set; }
        public int CodArtista  { get; set; }
        public DateOnly DataCriacao   { get; set; }
    }
}
