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

    }

}
