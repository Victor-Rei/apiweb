using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicaFavoritosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MusicaFavoritosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-musicafavorito/{codmusica}/{codusu}")]
        public async Task<IActionResult> InserirMusicaFavorito(int codmusica, int codusu)
        {
            var codmusicaParam = new SqlParameter("@codmusica", codmusica);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT INTO musica_favorito(codusuario,codmusica) VALUES (@codusu,@codmusica)",
                codusuParam, codmusicaParam
                );
            return Ok("Registro de usuário favoritando uma musica inserido no banco.");
            
        }
        [HttpDelete("deletar-musicafavorito/{codmusica}/{codusu}")]
        public async Task<IActionResult> DeletarMusicaFavorito(int codmusica, int codusu)
        {
            var codmusicaParam = new SqlParameter("@codmusica", codmusica);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM musica_favorito WHERE codmusica =  @codmusica AND codusuario = @codusu",
                codmusicaParam, codusuParam
                );
            return Ok("Registro de usuário favoritando uma musica deletado do banco.");
        }
    }
}
