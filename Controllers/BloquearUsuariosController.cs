using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BloquearUsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public BloquearUsuariosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-bloquearusuario/{codbloqueado}/{codbloqueador}")]
        public async Task<IActionResult> InserirBloqueio(int codbloqueado, int codbloqueador )
        {
            var codbloqueadoParam = new SqlParameter("@codbloqueado", codbloqueado);
            var codbloqueadorParam = new SqlParameter("@codbloqueador", codbloqueador);
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT bloquear_usuario(codbloqueador,codbloqueado) VALUES (@codbloqueador,@codbloqueado)",
                codbloqueadorParam, codbloqueadoParam
                );
            return Ok("Registro de usuário bloqueando outro inserido no banco.");
        }

     [HttpGet("buscar-bloqueio/{id}")]
 public async Task<ActionResult<IEnumerable<BloquearUsuario>>> BuscarBloqueio(int id)
 {
     var sql = @"
 SELECT m.*
 FROM bloquear_usuario m
 WHERE m.codbloqueador = {0}";

     var com = await _context.BloquearUsuarios
         .FromSqlRaw(sql, id)
         .AsNoTracking()
         .ToListAsync();

     if (com == null)
     {
         return NotFound("Bloqueio não encontrado.");
     }

     return Ok(com);
 }
    [HttpDelete("deletar-bloquearusuario/{codbloqueado}/{codbloqueador}")]
   public async Task<IActionResult> deletarBloqueio(int codbloqueado, int codbloqueador)
   {
       var codbloqueadoParam = new SqlParameter("@codbloqueado", codbloqueado);
       var codbloqueadorParam = new SqlParameter("@codbloqueador", codbloqueador);
       await _context.Database.ExecuteSqlRawAsync(
           "DELETE FROM bloquear_usuario WHERE codbloqueador = @codbloqueador AND codbloqueado  = @codbloqueado",
           codbloqueadorParam, codbloqueadoParam
           );
       return Ok("Registro de usuário bloqueando outro deletado no banco.");
   }
    }
}


