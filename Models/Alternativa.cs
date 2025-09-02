using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class Alternativa
    {
        [Key]
        public int CodAlternativa { get; set; }
        public int CodPergunta { get; set; }
        public string Texto { get; set; }
        public bool Correta { get; set; }
    }
}
