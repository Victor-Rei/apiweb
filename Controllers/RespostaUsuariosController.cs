using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RespostaUsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RespostaUsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-respostausuario/{codpergunta}/{codusuario}/{codalternativa}")]
        public async Task<IActionResult> InserirRespostaUsuario(int codpergunta,int codalternativa, int codusuario)
        {
            var codParam = new SqlParameter("@codpergunta", codpergunta);
            var codusuParam = new SqlParameter("@codusu", codusuario);
            var codaltParam = new SqlParameter("@codalternativa", codalternativa);


            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirRespostaUsuario @codusu,@codalternativa,@codpergunta",
                codusuParam, codaltParam, codParam
              );
            return Ok("Resposta de usuário inserida no banco");
        }
        [HttpDelete("deletar-respostausuario/{codusu}/{codper}")]
        public async Task<IActionResult> DeletarRespostaUsuario(int codusu, int codper)
        {
            var codParam = new SqlParameter("@codusu", codusu);
            var codperParam = new SqlParameter("@codper", codper);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarRespostaUsuario @codusu,@codper",
                codParam,codperParam
              );
            return Ok("Resposta de usuário deletada do banco");
        }
    }
}
