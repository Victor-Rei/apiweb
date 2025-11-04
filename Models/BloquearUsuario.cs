namespace DBheartzAPI.Models
{
    public class BloquearUsuario
    {
        public int CodBloqueado { get; set; }
        public int CodBloqueador { get; set; }
        public DateOnly DataBloqueio { get; set; }
    }
}
