namespace DBheartzAPI.Models
{
    public class SeguidorUsuario
    {
        public int CodSeguidor { get; set; }
        public int CodSeguido { get; set; }
        public DateOnly DataCriacao { get; set; }
    }
}
