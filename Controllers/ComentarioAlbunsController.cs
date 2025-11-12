using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentarioAlbunsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComentarioAlbunsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-comentarioalbum/{codalbum}/{codusu}")]
        public async Task<IActionResult> InserirComentarioAlbum(ComentarioAlbum dto, int codalbum, int codusu)
        {
            var codParam = new SqlParameter("@codalbum", codalbum);
            var codusuParam = new SqlParameter("@codusu", codusu);
            var conteudoParam = new SqlParameter("@conteudo", dto.Conteudo);
            var avalParam = new SqlParameter("@aval", dto.Avaliacao);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirComentarioAlbum @codusu,@codalbum,@conteudo,@aval",
                codusuParam, codParam, conteudoParam, avalParam
              );
            return Ok("Mensagem de álbum inserida no banco");
        }
        [HttpDelete("deletar-comentarioalbum/{codmen}")]
        public async Task<IActionResult> DeletarComentarioAlbum(int codmen)
        {
            var codParam = new SqlParameter("@codmensagem", codmen);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarComentarioAlbum @codmensagem",
                codParam
              );
            return Ok("Mensagem de álbum deletada do banco");
        }
         [HttpGet("buscar-comentarioalbum/{id}")]
 public async Task<ActionResult<IEnumerable<ComentarioAlbum>>> BuscarComentarioalbum(int id)
 {
     var art = await _context.Set<ComentarioAlbum>().FromSqlRaw("SELECT * FROM comentario_album WHERE codcomentarioalbum = {0}", id).FirstOrDefaultAsync();

     if (art == null)
     {
         return NotFound("Comentário de álbum não encontrado.");
     }

     return Ok(art);
 }
  [HttpGet("buscar-comentarioalbum/{id}/{codalbum}")]
 public async Task<ActionResult<IEnumerable<ComentarioAlbum>>> BuscarComentarioalbumPorUsuario(int id, int codalbum)
 {
     var art = await _context.Set<ComentarioAlbum>().FromSqlRaw("SELECT * FROM comentario_album WHERE codusuario = {0} AND codalbum = {1}", id,codalbum).FirstOrDefaultAsync();

     if (art == null)
     {
         return NotFound("Comentário de álbum não encontrado.");
     }

     return Ok(art);
 }
   [HttpGet("buscar-todoscomentarioalbum/{codalbum}")]
  public async Task<ActionResult<IEnumerable<ComentarioAlbum>>> BuscarTodosComentarioAlbum(int codalbum)
  {
      var sql = @"
  SELECT m.*
  FROM Comentario_Album m
  WHERE codalbum = {0}";

      var comunidades = await _context.ComentarioAlbuns
          .FromSqlRaw(sql,codalbum)
          .AsNoTracking()
          .ToListAsync();

      if (comunidades == null || comunidades.Count == 0)
      {
          return NotFound("Comentário de álbuns n existem.");
      }

      return Ok(comunidades);
  }
  [HttpGet("buscar-todoscomentarioalbumporusuario/{codusu}")]
public async Task<ActionResult<IEnumerable<ComentarioAlbum>>> BuscarTodosComentarioAlbumPorUsuario(int codusu)
{
    var sql = @"
SELECT m.*
FROM Comentario_Album m
WHERE codusuario = {0}";

    var comunidades = await _context.ComentarioAlbuns
        .FromSqlRaw(sql,codusu)
        .AsNoTracking()
        .ToListAsync();

    if (comunidades == null || comunidades.Count == 0)
    {
        return NotFound("Comentário de álbuns n existem.");
    }

    return Ok(comunidades);
}
    }
}





