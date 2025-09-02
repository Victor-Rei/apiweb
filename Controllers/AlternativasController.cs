using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlternativasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlternativasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-alternativa/{codpergunta}")]
        public async Task<IActionResult> InserirAlternativa(Alternativa dto, int codpergunta)
        {
            var codParam = new SqlParameter("@codpergunta", codpergunta);
            var textoParam = new SqlParameter("@texto", dto.Texto);
            var corParam = new SqlParameter("@cor", dto.Correta);


            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirAlternativa @codpergunta,@texto,@cor",
                codParam, textoParam,corParam
              );
            return Ok("Alternativa inserida no banco");
        }
        [HttpDelete("deletar-alternativa/{codalternativa}")]
        public async Task<IActionResult> DeletarAlternativa(int codalternativa)
        {
            var codParam = new SqlParameter("@codalternativa", codalternativa);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarAlternativa @codalternativa",
                codParam
              );
            return Ok("Alternativa deletada do banco");
        }
    }
}
