using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerguntasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PerguntasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-pergunta/{codquiz}")]
        public async Task<IActionResult> InserirPergunta(Pergunta dto, int codquiz)
        {
            var codParam = new SqlParameter("@codquiz", codquiz);
            var enunciaParam = new SqlParameter("@enunciado", dto.Enunciado);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirPergunta @codquiz,@enunciado",
                codParam, enunciaParam 
              );
            return Ok("Pergunta inserida no banco");
        }
        [HttpDelete("deletar-pergunta/{codpergunta}")]
        public async Task<IActionResult> DeletarPergunta(int codpergunta)
        {
            var codParam = new SqlParameter("@codpergunta", codpergunta);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarPergunta @codpergunta",
                codParam
              );
            return Ok("Pergunta deletada do banco");
        }
         [HttpGet("buscar-pergunta/{id}")]
 public async Task<ActionResult<IEnumerable<Pergunta>>> BuscarPergunta(int id)
 {
     var per = await _context.Perguntas
.Where(a => a.CodPergunta == id)
.Select(a => new Pergunta
{
    CodQuiz = a.CodQuiz,
    Enunciado = a.Enunciado,
    CodPergunta = a.CodPergunta
})
.FirstOrDefaultAsync();

     if (per == null)
     {
         return NotFound("Pergunta não encontrada.");
     }

     return Ok(per);
 }
     [HttpGet("buscar-todospergunta/{codper}")]
    public async Task<ActionResult<IEnumerable<Pergunta>>> BuscarTodosPergunta(int codper)
    {
        var sql = @"
    SELECT m.*
    FROM Pergunta m
    WHERE m.codquiz = {0}";

        var comunidades = await _context.Perguntas
            .FromSqlRaw(sql,codper)
            .AsNoTracking()
            .ToListAsync();

        if (comunidades == null || comunidades.Count == 0)
        {
            return NotFound("Perguntas n existem.");
        }

        return Ok(comunidades);
    }
    }
}


