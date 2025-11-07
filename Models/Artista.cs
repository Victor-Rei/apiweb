using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DBheartzAPI.Models
{
    [Table("artista_grupo")]
    public class Artista
    {
        [Key]
        public int CodArtista { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
         [Column("genero_musical")]
        public string GeneroMusical { get; set; }
        public decimal Avaliacao { get; set; }
        public string Foto { get; set; }
        public string? Produtora { get; set;}
        public DateOnly DataCriacao { get; set; }
        public byte[] Senha { get; set; }

    }
}




