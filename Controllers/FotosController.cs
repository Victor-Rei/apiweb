using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FotosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FotosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-foto")]
        public async Task<IActionResult> InserirFoto(Foto dto)
        {
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var caminhoParam = new SqlParameter("@caminho",dto.Caminho);
            var custoParam = new SqlParameter("@custo", dto.CustoPontos);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirFoto @nome,@caminho,@custo",
                nomeParam, caminhoParam,custoParam
                );
            return Ok("Foto inserida no banco.");
        }
        [HttpDelete("deletar-foto/{codfoto}")]
        public async Task<IActionResult> DeletarFoto(int codfoto)
        {
            var codfotoParam = new SqlParameter("@codfoto", codfoto);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarFoto @codfoto",
                codfotoParam
                );
            return Ok("Foto deletada do banco.");
        }
          [HttpGet("buscar-todosfoto")]
 public async Task<ActionResult<IEnumerable<Foto>>> BuscarTodosFoto()
 {
     var sql = @"
 SELECT m.*
 FROM foto m";

     var comunidades = await _context.Fotos
         .FromSqlRaw(sql)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Fotos n existem.");
     }

     return Ok(comunidades);
 }
   [HttpGet("buscar-foto/{codfoto}")]
  public async Task<ActionResult<IEnumerable<Foto>>> BuscarTodosFoto(int codfoto)
  {
      var sql = @"
  SELECT m.*
  FROM foto m
  WHERE m.codfoto = {0}";

      var comunidades = await _context.Fotos
          .FromSqlRaw(sql,codfoto)
          .AsNoTracking()
          .FirstOrDefaultAsync();

      if (comunidades == null)
      {
          return NotFound("Fotos n existem.");
      }

      return Ok(comunidades);
  }
    }
}



