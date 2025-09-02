using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurtidaMensagemMuraisController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CurtidaMensagemMuraisController (AppDbContext context) 
        {
            _context = context;
        }
        [HttpPost("inserir-curtidamensagemmural/{codusu}/{codmensagemmural}")]
        public async Task<IActionResult> InserirCurtidaMensagemMural(int codusu, int codmensagemmural)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codmensagemmural", codmensagemmural);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirCurtidaMensagemMural @codusu,@codmensagemmural",
                codUsuParam, codmensagemParam
                );
            return Ok("Curtida de mensagem de mural inserida no banco.");
        }
        [HttpDelete("deletar-curtidamensagemmural/{codusu}/{codmensagemmural}")]
        public async Task<IActionResult> DeletarCurtidaMensagemMural(int codusu, int codmensagemmural)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codmensagemmural", codmensagemmural);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarCurtidaMensagemMural @codusu,@codmensagemmural",
                codUsuParam, codmensagemParam
                );
            return Ok("Curtida de mensagem de mural deletada do banco.");
        }
    }
}
