using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BloquearUsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BloquearUsuariosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-bloquearusuario/{codbloqueado}/{codbloqueador}")]
        public async Task<IActionResult> InserirBloqueio(int codbloqueado, int codbloqueador )
        {
            var codbloqueadoParam = new SqlParameter("@codbloqueado", codbloqueado);
            var codbloqueadorParam = new SqlParameter("@codbloqueador", codbloqueador);
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT bloquear_usuario(codbloqueador,codbloqueado) VALUES (@codbloqueador,@codbloqueado)",
                codbloqueadorParam, codbloqueadoParam
                );
            return Ok("Registro de usuário bloqueando outro inserido no banco.");
        }

    }
}
