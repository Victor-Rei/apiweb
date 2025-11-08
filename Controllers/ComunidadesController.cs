using DBheartzAPI.Data;
using DBheartzAPI.DTO;
using DBheartzAPI.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComunidadesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComunidadesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-comunidade")]
        public async Task<IActionResult> InserirComunidade(Comunidade comunidade) {
            var nomeParam = new SqlParameter("@nomecom", comunidade.Nome);
            var descParam = new SqlParameter("@desc", comunidade.Descricao);
            var codParam = new SqlParameter("@codfun", comunidade.CodFunc);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirComunidade @nomecom, @codfun,@desc",
                nomeParam, codParam, descParam
            );
            return Ok("Comunidade inserida no banco.");
        }

        [HttpPut("alterar-comunidade/{id}")]
        public async Task<IActionResult> AtualizarComunidade(int id,Comunidade comunidade)
        {
            var nomeParam = new SqlParameter("@nomecom", comunidade.Nome);
            var descParam = new SqlParameter("@desc", comunidade.Descricao);
            var codParam = new SqlParameter("@codcom", id);


            await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarComunidade @codcom, @nomecom,@desc",
                codParam, nomeParam, descParam
            );
            return Ok("Comunidade atualizada no banco.");
        }
        [HttpDelete("deletar-comunidade/{id}")]
        public async Task<IActionResult> DeletarComunidade(int id)
        {
            var codParam = new SqlParameter("@codcom", id);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarComunidade @codcom",
                codParam
            );
            return Ok("Comunidade deletada no banco.");
        }
    [HttpGet("buscar-comunidade/{id}")]
public async Task<ActionResult<IEnumerable<Comunidade>>> BuscarComunidade(int id)
{
    var com = await _context.Set<Comunidade>().FromSqlRaw("SELECT * FROM comunidade WHERE codcomunidade = {0}", id).FirstOrDefaultAsync();

    if (com == null)
    {
        return NotFound("Comunidade não encontrada.");
    }

    return Ok(com);
}
 // GET: api/comunidades
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Comunidade>>> GetComunidades()
    {
        var comunidades = await _context.Comunidades.ToListAsync();
        return Ok(comunidades);
    }
   [HttpGet("count")]
   public async Task<ActionResult<int>> GetTotalComunidades()
   {
       int count = await _context.Comunidades
.FromSqlRaw("SELECT * FROM comunidade") // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    [HttpGet("buscar-todoscomunidade")]
 public async Task<ActionResult<IEnumerable<Comunidade>>> BuscarTodosComunidade()
 {
     var sql = @"
 SELECT m.*
 FROM Comunidade m";

     var comunidades = await _context.Comunidades
         .FromSqlRaw(sql)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Comunidades n existem.");
     }

     return Ok(comunidades);
 }
    }
}




