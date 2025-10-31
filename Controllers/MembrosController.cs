using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MembrosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-membro/{codUsu}/{codCom}")]
        public async Task<IActionResult> InserirMembro(int codUsu, int codCom)
        {
            var codUserParam = new SqlParameter("@codusuario",codUsu);
            var codComParam = new SqlParameter("@codcomunidade",codCom);
            await _context.Database.ExecuteSqlRawAsync(
             "EXEC inserirMembro @codusuario,@codcomunidade",
             codUserParam, codComParam
                );
            return Ok("Membro inserido no banco.");
        }
        [HttpPost("deletar-membro/{codUsu}/{codCom}")]
        public async Task<IActionResult> DeletarMembro(int codUsu, int codCom)
        {
            var codUserParam = new SqlParameter("@codusuario",codUsu);
            var codComParam = new SqlParameter("@codcomunidade", codCom);
            await _context.Database.ExecuteSqlRawAsync(
             "EXEC deletarMembro @codusuario,@codcomunidade",
             codUserParam, codComParam
                );
            return Ok("Membro deletado do banco.");
        }
          [HttpGet("comunidades-por-usuario/{codUsu}")]
  public async Task<ActionResult<IEnumerable<Comunidade>>> BuscarComunidadesPorUsuario(int codUsu)
  {
      var sql = @"
  SELECT c.*
  FROM membro m
  INNER JOIN comunidade c ON m.codcomunidade = c.codcomunidade
  WHERE m.codusuario = {0}";

      var comunidades = await _context.Comunidades
          .FromSqlRaw(sql, codUsu)
          .AsNoTracking()
          .ToListAsync();

      if (comunidades == null || comunidades.Count == 0)
      {
          return NotFound("O usuário não participa de nenhuma comunidade.");
      }

      return Ok(comunidades);
  }
       [HttpGet("usuario-por-comunidades/{codUsu}")]
     public async Task<ActionResult<IEnumerable<Comunidade>>> BuscarUsuarioPorComunidade(int codUsu)
     {
         var sql = @"
     SELECT c.*
     FROM membro m
     INNER JOIN usuario c ON m.codusuario = c.codusuario
     WHERE m.codcomunidade = {0}";

         var comunidades = await _context.Usuarios
             .FromSqlRaw(sql, codUsu)
             .AsNoTracking()
             .ToListAsync();

         if (comunidades == null || comunidades.Count == 0)
         {
             return NotFound("A comunidade não possui nenhum usuário.");
         }

         return Ok(comunidades);
     }
    }
}


