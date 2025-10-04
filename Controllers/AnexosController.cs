using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnexosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnexosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-anexo/{codconteudo}")]
        public async Task<IActionResult> InserirAnexo(Anexo dto, int codconteudo)
        {
            var codParam = new SqlParameter("@codorigem", codconteudo);
            var urlParam = new SqlParameter("@url", dto.Url);
            var tiposagemParam = new SqlParameter("@tipomensagem", dto.TipoMensagem);
            var tipoquivoParam = new SqlParameter("@tipoarquivo", dto.TipoArquivo);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirAnexo @codorigem,@url,@tipomensagem,@tipoarquivo",
                codParam, urlParam, tiposagemParam, tipoquivoParam
              );
            return Ok("Anexo inserido no banco");
        }
        [HttpDelete("deletar-anexo/{codanexo}")]
        public async Task<IActionResult> DeletarAnexo(int codanexo)
        {
            var codParam = new SqlParameter("@codanexo", codanexo);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarAnexo @codanexo",
                codParam
              );
            return Ok("Anexo deletado do banco");
        }

           [HttpGet("buscar-anexo/{id}")]
   public async Task<ActionResult<IEnumerable<Anexo>>> BuscarAnexo(int id)
   {
       var sql = "SELECT * FROM anexo WHERE codanexo = {0}";

       var rp = await _context.Anexos
           .FromSqlRaw(sql,id)
           .AsNoTracking()
           .FirstOrDefaultAsync();
       if (rp == null)
       {
           return NotFound("Anexo não encontrado.");
       }

       return Ok(rp);
   }
    }
}

