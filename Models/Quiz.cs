using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DBheartzAPI.Models
{
    public class Quiz
    {
        [Key]
        public int CodQuiz { get; set; }
        public int CodFunc { get; set; }
        public string Nome { get; set; }
        public string Tipo { get; set; }
        public string Descricao { get; set; }
        public string Foto { get; set; }

        public DateOnly DataCriacao { get; set; }
    }
}
