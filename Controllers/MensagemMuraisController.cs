using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MensagemMuraisController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MensagemMuraisController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-mensagemmural/{codmural}")]
        public async Task<IActionResult> InserirMensagemMural(MensagemMural dto, int codmural)
        {
            var codUsuParam = new SqlParameter("@codmural", codmural);
            var conteudoParam = new SqlParameter("@conteudo", dto.Conteudo); 
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirMensagemMural @codmural,@conteudo",
                codUsuParam, conteudoParam
                );
            return Ok("Mensagem de mural inserida no banco.");
        }
        [HttpDelete("deletar-mensagemmural/{codmensagemmural}")]
        public async Task<IActionResult> DeletarMensagemMural(int codmensagemmural)
        {
            var codmenParam = new SqlParameter("@codmensagem", codmensagemmural);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarMensagemMural @codmensagem", codmenParam
                );
            return Ok("Mensagem de mural deletada do banco");
        }
          [HttpGet("buscar-mensagemmural/{id}")]
  public async Task<ActionResult<IEnumerable<MensagemMural>>> BuscarMensagemMural(int id)
  {
    
var com = await _context.Set<MensagemMural>().FromSqlRaw("SELECT * FROM mensagem_mural WHERE codmensagemmural = {0})", id).FirstOrDefaultAsync();

      if (com == null)
      {
          return NotFound("Mensagem de mural não encontrada.");
      }

      return Ok(com);
  }
         [HttpGet("buscar-mensagemmural2/{id}")]
       public async Task<ActionResult<IEnumerable<MensagemMural>>> BuscarMensagemMural2(int id)
       {
           // var com = await _context.Set<MensagemMural>().FromSqlRaw("SELECT * FROM mensagem_mural WHERE codmural = (SELECT codmural FROM mural WHERE codartista = {0})", id).FirstOrDefaultAsync();

           var sql = @"
       SELECT m.*
       FROM mensagem_mural m
       INNER JOIN mural c ON m.codmural = c.codmural
       WHERE c.codartista = {0}";

           var com = await _context.MensagemMurais
               .FromSqlRaw(sql, id)
               .AsNoTracking()
               .ToListAsync();

           if (com == null)
           {
               return NotFound("Mensagem de mural não encontrada.");
           }

           return Ok(com);
       }
    }
}


