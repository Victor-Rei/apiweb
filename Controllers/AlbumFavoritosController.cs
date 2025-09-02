using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlbumFavoritosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AlbumFavoritosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-albumfavorito/{codalbum}/{codusu}")]
        public async Task<IActionResult> InserirAlbumFavorito(int codalbum, int codusu)
        {
            var codalbumParam = new SqlParameter("@codalbum", codalbum);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirAlbumFavorito @codusu,@codalbum",
                codusuParam, codalbumParam
                );
            return Ok("Registro de usuário favoritando um álbum inserido no banco.");
        }
        [HttpDelete("deletar-albumfavorito/{codalbum}/{codusu}")]
        public async Task<IActionResult> DeletarAlbumFavorito(int codalbum, int codusu)
        {
            var codalbumParam = new SqlParameter("@codalbum", codalbum);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarAlbumFavorito @codalbum,@codusu",
                codalbumParam, codusuParam
                );
            return Ok("Registro de usuário favoritando um álbum deletado do banco.");
        }
    }
}

