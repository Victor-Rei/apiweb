using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using DBheartzAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurtidaComentarioAlbunsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CurtidaComentarioAlbunsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-curtidacomentarioalbum/{codusu}/{codcomentarioalbum}")]
        public async Task<IActionResult> InserirCurtidaComentarioAlbum(int codusu, int codcomentarioalbum)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codcomentarioalbum", codcomentarioalbum);
            await _context.Database.ExecuteSqlRawAsync(
                  "INSERT curtida_comentario_show(codcomentarioshow,codusuario) VALUES (@codcomentarioShow,@codusu)",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de álbum inserida no banco.");
        }
        [HttpDelete("deletar-curtidacomentarioalbum/{codusu}/{codcomentarioalbum}")]
        public async Task<IActionResult> DeletarCurtidaComentarioAlbum(int codusu, int codcomentarioalbum)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codcomentarioalbum", codcomentarioalbum);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarCurtidaComentarioAlbum @codcomentarioalbum,@codusu",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de álbum deletada do banco.");
        }
         [HttpGet("buscar-todoscurtidacomentarioalbum/{codcomentarioalbum}")]
 public async Task<ActionResult<IEnumerable<CurtidaComentarioAlbum>>> BuscarTodosComentarioalbum(int codcomentarioalbum)
 {
     var sql = @"
 SELECT m.*
 FROM curtida_comentario_album m
 WHERE codcomentarioalbum = {0}";

     var comunidades = await _context.CurtidaComentarioAlbuns
         .FromSqlRaw(sql, codcomentarioalbum)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Curtida de comentário de álbuns n existem.");
     }

     return Ok(comunidades);
 }
    }
}



