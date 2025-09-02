using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class RespostaUsuario
    {
        public int CodPergunta { get; set; }
        public int CodAlternativa { get; set; }
        public string CodUsuario { get; set; }

    }
}
