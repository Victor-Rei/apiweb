using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;

namespace DBheartzAPI.Models
{
    public class Anexo
    {
        [Key]
        public int CodAnexo { get; set; }
        public int CodConteudo { get; set; }
                [Column("tipo_mensagem")]
        public string TipoMensagem { get; set; }
                [Column("tipo_arquivo")]
        public string TipoArquivo { get; set; }
        public string Url { get; set; }
    }
}


