using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBheartzAPI.Models
{
    [Table("mensagem_chat")]
    public class MensagemChat
    {
        [Key]
        public int CodMensagemChat { get; set; }
        public int Codusuario { get; set; }
        public int CodChat { get; set; }
        public string Conteudo { get; set; }
        public DateOnly DataCriacao { get; set; }

    }
}
