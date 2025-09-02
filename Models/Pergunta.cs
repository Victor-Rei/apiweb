using System.ComponentModel.DataAnnotations;

namespace DBheartzAPI.Models
{
    public class Pergunta
    {
        [Key]
        public int CodPergunta { get; set; }
        public int CodQuiz { get; set; }
        public string Enunciado { get; set; }
    }
}
