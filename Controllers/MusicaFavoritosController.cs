using DBheartzAPI.Data;
using DBheartzAPI.Models;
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
         [HttpGet("buscar-musicafavorito/{codUsu}")]
 public async Task<ActionResult<IEnumerable<MusicaFavorito>>> BuscarMusicaFavorito(int codUsu)
 {
     var sql = @"
 SELECT m.*
 FROM musica_favorito m
 WHERE m.codusuario = {0}";

     var comunidades = await _context.MusicaFavoritos
         .FromSqlRaw(sql, codUsu)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("O usuário não favoritou nenhuma música.");
     }

     return Ok(comunidades);
 }
    [HttpGet("count/{codmusica}")]
   public async Task<ActionResult<int>> GetTotalMusicaFavoritos(int codmusica)
   {
       int count = await _context.MusicaFavoritos
.FromSqlRaw("SELECT * FROM musica_favorito WHERE codmusica = {0} ", codmusica) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    }
}


