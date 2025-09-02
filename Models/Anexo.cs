using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DBheartzAPI.Models
{
    public class Anexo
    {
        [Key]
        public int CodAnexo { get; set; }
        public int CodConteudo { get; set; }
        public string TipoMensagem { get; set; }
        public string TipoArquivo { get; set; }
        public string Url { get; set; }
    }
}
