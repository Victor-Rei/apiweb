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
         [HttpGet("buscar-alternativa/{id}")]
 public async Task<ActionResult<IEnumerable<Alternativa>>> BuscarAlternativa(int id)
 {
     var alt = await _context.Alternativas
.Where(a => a.CodAlternativa == id)
.Select(a => new Alternativa
{
    Correta = a.Correta,
    Texto = a.Texto,
    CodPergunta = a.CodPergunta,
    CodAlternativa = a.CodAlternativa
})
.FirstOrDefaultAsync();

     if (alt == null)
     {
         return NotFound("Alternativa não encontrada.");
     }

     return Ok(alt);
 }
       [HttpGet("buscar-todosalternativa/{codalternativa}")]
      public async Task<ActionResult<IEnumerable<Alternativa>>> BuscarTodosAlternativa(int codalternativa)
      {
          var sql = @"
      SELECT m.*
      FROM alternativa m
      WHERE codpergunta = {0}";

          var comunidades = await _context.Alternativas
              .FromSqlRaw(sql,codalternativa)
              .AsNoTracking()
              .ToListAsync();

          if (comunidades == null || comunidades.Count == 0)
          {
              return NotFound("Alternativas n existem.");
          }

          return Ok(comunidades);
      }
        [HttpGet("buscar-alternativacorreta/{codper}")]
  public async Task<ActionResult<IEnumerable<Alternativa>>> BuscarAlternativaCorreta(int codper)
  {
      var sql = @"
  SELECT m.*
  FROM alternativa m
  WHERE codpergunta = {0} AND correta = 1";

      var alternativas = await _context.Alternativas
          .FromSqlRaw(sql,codper)
          .FirstOrDefaultAsync();

      if (alternativas == null)
      {
          return NotFound("alternativas n existem.");
      }

      return Ok(alternativas);
  }
    }
}




