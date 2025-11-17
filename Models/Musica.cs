using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using NuGet.Versioning;
namespace DBheartzAPI.Models
{
    [Table("musica")]
    public class Musica
    {
        [Key]
        public int CodMusica { get; set; }
        public int CodAlbum { get; set; }
        public decimal Avaliacao { get; set; }
        public string Nome { get; set; }
        public string Duracao { get; set; }
        public string Letra { get; set; }
        public string Idioma { get; set; }
        public DateOnly DataCriacao { get; set; }
         [NotMapped] // <-- Adicione esta linha
        public string? FotoCapaAlbum { get; set; }

    }
}


