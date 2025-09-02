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
    }
}
