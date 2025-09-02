using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MembrosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-membro/{codUsu}/{codCom}")]
        public async Task<IActionResult> InserirMembro(int codUsu, int codCom)
        {
            var codUserParam = new SqlParameter("@codusuario",codUsu);
            var codComParam = new SqlParameter("@codcomunidade",codCom);
            await _context.Database.ExecuteSqlRawAsync(
             "EXEC inserirMembro @codusuario,@codcomunidade",
             codUserParam, codComParam
                );
            return Ok("Membro inserido no banco.");
        }
        [HttpPost("deletar-membro/{codUsu}/{codCom}")]
        public async Task<IActionResult> DeletarMembro(int codUsu, int codCom)
        {
            var codUserParam = new SqlParameter("@codusuario",codUsu);
            var codComParam = new SqlParameter("@codcomunidade", codCom);
            await _context.Database.ExecuteSqlRawAsync(
             "EXEC deletarMembro @codusuario,@codcomunidade",
             codUserParam, codComParam
                );
            return Ok("Membro deletado do banco.");
        }
    }
}
