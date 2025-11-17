using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBheartzAPI.Models
{
    [Table("resposta_comentario_album")]
    public class RespostaComentarioAlbum
    {
        [Key]
        public int CodResposta { get; set; }
        public int CodComentarioAlbum { get; set; }
        public int CodUsuario { get; set; }
        public string Conteudo { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.Now.Date;

        public ComentarioAlbum ComentarioAlbum { get; set; }
        public Usuario Usuario { get; set; }
    }
}
