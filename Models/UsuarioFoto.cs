

using System.ComponentModel.DataAnnotations.Schema;

namespace DBheartzAPI.Models
{
    [Table("usuario_foto")]
    public class UsuarioFoto
    {
        public int CodUsuario { get; set; }
        public int CodFoto { get; set; }
        public DateOnly DataTroca { get; set; }
    }
}
