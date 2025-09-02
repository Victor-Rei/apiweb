using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    [Table("chat")]
    public class Chat
    {
        [Key]
        public int CodChat { get; set; }
        public int CodComunidade { get; set; }
        public string Nome { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
