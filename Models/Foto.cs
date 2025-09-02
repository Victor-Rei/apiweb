using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class Foto
    {
        [Key]
        public int CodFoto { get; set; }
        public int CustoPontos { get; set; }
        public string Nome { get; set; }
        public string Caminho { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
