using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBheartzAPI.Models
{

    [Table("curtida_mensagem_mural")]
    public class CurtidaMensagemMural
    {
        public int CodUsuario { get; set; }
        public int CodMural { get; set; }
        public DateOnly DataCriacao { get; set; }


    }
}
