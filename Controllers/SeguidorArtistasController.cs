using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeguidorArtistasController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SeguidorArtistasController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-seguidorartista/{codseguidor}/{codseguido}")]
        public async Task<IActionResult> InserirSeguidorArtista(int codseguidor, int codseguido)
        {
            var codseguidorParam = new SqlParameter("@codseguidor", codseguidor);
            var codseguidoParam = new SqlParameter("@codseguido", codseguido);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirSeguidorArtista @codseguidor,@codseguido",
                codseguidorParam, codseguidoParam
                );
            return Ok("Registro de usuário seguindo um artista inserido no banco.");
        }
        [HttpDelete("deletar-seguidorartista/{codseguidor}/{codseguido}")]
        public async Task<IActionResult> DeletarSeguidorArtista(int codseguidor, int codseguido)
        {
            var codseguidorParam = new SqlParameter("@codseguidor", codseguidor);
            var codseguidoParam = new SqlParameter("@codseguido", codseguido);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarSeguidorArtista @codseguidor,@codseguido",
                codseguidorParam, codseguidoParam
                );
            return Ok("Registro de usuário seguindo um artista deletado do banco.");
        }
            [HttpGet("verificar-seguidorartista/{codseguidor}/{codseguido}")]
  public async Task<IActionResult> VerificarSeguidorArtista(int codseguidor, int codseguido)
  {
      var sql = @"
  SELECT CASE WHEN EXISTS (
      SELECT 1 FROM seguidor_artista 
      WHERE codseguidor = @codseguidor AND codseguido = @codseguido
  ) THEN 1 ELSE 0 END AS Value";

      var resultado = await _context.Database.SqlQueryRaw<int>(sql,
          new SqlParameter("@codseguidor", codseguidor),
          new SqlParameter("@codseguido", codseguido)
      ).FirstAsync();

      return Ok(new { segue = resultado == 1 });
  }
    [HttpGet("contar-seguidorartista/{codseguido}")]
  public async Task<IActionResult> ContarSeguidorArtista( int codseguido)
  {
      var sql = @"

SELECT * FROM seguidor_artista 
WHERE codseguido = @codseguido";

      var resultado = await _context.Database.SqlQueryRaw<int>(sql,
          new SqlParameter("@codseguido", codseguido)
      ).CountAsync();

      return Ok(resultado);
  }
    }
  
}




