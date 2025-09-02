using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DBheartzAPI.Models
{
    public class MensagemArtista

    {
        [Key]
        public int CodMensagemArtista { get; set; }
        public int CodArtista { get; set; }
        public int CodUsuario { get; set; }
        public string Conteudo { get; set; }
        public decimal Avaliacao { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
