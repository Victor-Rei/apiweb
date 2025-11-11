using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeguidorUsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SeguidorUsuariosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-seguidorusuario/{codseguidor}/{codseguido}")]
        public async Task<IActionResult> InserirSeguidorUsuario(int codseguidor, int codseguido)
        {
            var codseguidorParam = new SqlParameter("@codseguidor", codseguidor);
            var codseguidoParam = new SqlParameter("@codseguido", codseguido);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirSeguidorUsuario @codseguidor,@codseguido",
                codseguidorParam, codseguidoParam
                );
            return Ok("Registro de usuário seguindo outro usuário inserido no banco.");
        }
        [HttpDelete("deletar-seguidorusuario/{codseguidor}/{codseguido}")]
        public async Task<IActionResult> DeletarSeguidorUsuario(int codseguidor, int codseguido)
        {
            var codseguidorParam = new SqlParameter("@codseguidor", codseguidor);
            var codseguidoParam = new SqlParameter("@codseguido", codseguido);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarSeguidorUsuario @codseguidor,@codseguido",
                codseguidorParam, codseguidoParam
                );
            return Ok("Registro de usuário seguindo outro usuário deletado do banco.");
        }
          [HttpPost("verificar-seguidorusuario/{codseguidor}/{codseguido}")]
  public async Task<IActionResult> VerificarSeguidorUsuario(int codseguidor, int codseguido)
  {
      var sql = @"
  SELECT CASE WHEN EXISTS (
      SELECT 1 FROM seguidor_usuario 
      WHERE codseguidor = @codseguidor AND codseguido = @codseguido
  ) THEN 1 ELSE 0 END AS Value";

      var resultado = await _context.Database.SqlQueryRaw<int>(sql,
          new SqlParameter("@codseguidor", codseguidor),
          new SqlParameter("@codseguido", codseguido)
      ).FirstAsync();

      return Ok(new { segue = resultado == 1 });
  }
     [HttpGet("count-seguidor/{codseguido}")]
   public async Task<ActionResult<int>> CountSeguidor(int codseguido)
   {
       SqlParameter codseguidoParam = new SqlParameter("@codseguido",codseguido);
       int count = await _context.SeguidorUsuarios
.FromSqlRaw("SELECT * FROM seguidor_usuario WHERE codseguido = @codseguido",codseguidoParam) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
      [HttpGet("count-seguido/{codseguidor}")]
   public async Task<ActionResult<int>> CountSeguido(int codseguidor)
   {
       SqlParameter codseguidorParam = new SqlParameter("@codseguidor", codseguidor);
       int count = await _context.SeguidorUsuarios
.FromSqlRaw("SELECT * FROM seguidor_usuario WHERE codseguidor = @codseguidor", codseguidorParam) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    }
}



