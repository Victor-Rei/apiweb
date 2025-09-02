using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    [Table("membro")]
    public class Membro
    {
        public int CodUsuario { get; set; }
        public int CodComunidade { get; set; }
        public DateOnly DataEntrada { get; set; }

    }
}
