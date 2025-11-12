using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtistaFavoritosController :ControllerBase
    {
        private readonly AppDbContext _context;
        public ArtistaFavoritosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-artistafavorito/{codusu}/{codartista}")]
        public async Task<IActionResult> InserirArtistaFavorito( int codusu, int codartista)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codartistaParam = new SqlParameter("@codartista",codartista);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirArtistaFavorito @codartista,@codusu",
                codUsuParam, codartistaParam
                );
            return Ok("Artista Favorito inserido no banco.");
        }
        [HttpDelete("deletar-artistafavorito/{codusu}/{codartista}")]
        public async Task<IActionResult> DeletarArtistaFavorito(int codusu, int codartista)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codartistaParam = new SqlParameter("@codartista", codartista);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarArtistaFavorito @codartista,@codusu",
                codUsuParam, codartistaParam
                );
            return Ok("Artista Favorito deletado do banco.");
        }
            [HttpGet("buscar-artistafavorito/{codUsu}")]
    public async Task<ActionResult<IEnumerable<ArtistaFavorito>>> BuscarArtistaFavorito(int codUsu)
    {
        var sql = @"
    SELECT m.*
    FROM artista_favorito m
    WHERE m.codusuario = {0}";

        var comunidades = await _context.ArtistaFavoritos
            .FromSqlRaw(sql, codUsu)
            .AsNoTracking()
            .ToListAsync();

        if (comunidades == null || comunidades.Count == 0)
        {
            return NotFound("O usuário não favoritou nenhum artista.");
        }

        return Ok(comunidades);
    }

   [HttpGet("count/{codartista}")]
   public async Task<ActionResult<int>> GetTotalArtistaFavoritos(int codartista)
   {
       int count = await _context.MusicaFavoritos
.FromSqlRaw("SELECT * FROM artista_favorito WHERE codartista = {0} ", codartista) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    }

}


