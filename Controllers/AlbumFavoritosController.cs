using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DBheartzAPI.Models;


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
         [HttpGet("buscar-albumfavorito/{codUsu}")]
 public async Task<ActionResult<IEnumerable<AlbumFavorito>>> BuscarAlbumFavorito(int codUsu)
 {
     var sql = @"
 SELECT m.*
 FROM album_favorito m
 WHERE m.codusuario = {0}";

     var comunidades = await _context.AlbumFavoritos
         .FromSqlRaw(sql, codUsu)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("O usuário não favoritou nenhum álbum.");
     }

     return Ok(comunidades);
 }
    [HttpGet("count/{codalbum}")]
   public async Task<ActionResult<int>> GetTotalAlbumFavoritos(int codalbum)
   {
       int count = await _context.AlbumFavoritos
.FromSqlRaw("SELECT * FROM album_favorito WHERE codalbum = {0} ", codalbum) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    }
}




