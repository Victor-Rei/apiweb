using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;


namespace DBheartzAPI.DTO
{
    public class UsuarioDTO
    {
        private string _fone;
        [Key]
        public int? CodUsuario { get; set; }
        public string? Email { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public char Sexo { get; set; }
        public int Ponto { get; set; }
        public string? Foto { get; set; }
        public string? Fone
        {
            get => _fone;
            set => _fone = formatarFone(value);
        }
        public DateOnly DataNascimento { get; set; }
        public string? Codigo { get; set; }
        public DateOnly DataCriacao { get; set; }
        public string? Senha { get; set; }
        public string? SenhaAtual { get; set; }
        private string formatarFone(string fone)
        {
             // Remove tudo que não for número
  string numeros = Regex.Replace(fone, "[^0-9]", "");

  // Garante que tem exatamente 11 dígitos
  if (numeros.Length != 11)
      throw new FormatException("Número de telefone inválido. Deve conter 11 dígitos.");

  // Converte pra UInt64 (se quiser garantir que é número mesmo)
  ulong numero = Convert.ToUInt64(numeros);

  // Formata como (00) 00000-0000
  return numero.ToString(@"(00) 00000-0000");
        }
    }
}


