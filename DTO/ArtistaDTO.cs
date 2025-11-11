using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DBheartzAPI.DTO
{
    public class ArtistaDTO
    {
        public int CodArtista { get; set; }
        public string Email { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public string? GeneroMusical { get; set; }
        public int Avaliacao { get; set; }
        public string? Foto { get; set; }
        public string? Produtora { get; set; }
        public DateOnly DataCriacao { get; set; }
        public string Senha { get; set; }
    }
}

