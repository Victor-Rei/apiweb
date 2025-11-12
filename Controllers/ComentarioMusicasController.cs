using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComentarioMusicasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComentarioMusicasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-comentariomusica/{codmusica}/{codusu}")]
        public async Task<IActionResult> InserirComentarioMusica(ComentarioMusica dto, int codmusica, int codusu)
        {
            var codParam = new SqlParameter("@codMusica", codmusica);
            var codusuParam = new SqlParameter("@codusu", codusu);
            var conteudoParam = new SqlParameter("@conteudo", dto.Conteudo);
            var avalParam = new SqlParameter("@aval", dto.Avaliacao);

          
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT INTO comentario_musica(codusuario,codmusica,conteudo,avaliacao) VALUES (@codusu,@codMusica,@conteudo,@aval)",
                codusuParam, codParam, conteudoParam, avalParam
              );
            return Ok("Mensagem de álbum inserida no banco");
        }
        [HttpDelete("deletar-comentarioMusica/{codmen}")]
        public async Task<IActionResult> DeletarComentarioMusica(int codmen)
        {
            var codParam = new SqlParameter("@codmensagem", codmen);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarComentarioMusica @codmensagem",
                codParam
              );
            return Ok("Mensagem de álbum deletada do banco");
        }
           [HttpGet("buscar-comentariomusica/{id}")]
   public async Task<ActionResult<IEnumerable<ComentarioMusica>>> BuscarComentarioMusica(int id)
   {
       var art = await _context.Set<ComentarioMusica>().FromSqlRaw("SELECT * FROM comentario_musica WHERE codcomentariomusica = {0}", id).FirstOrDefaultAsync();

       if (art == null)
       {
           return NotFound("Comentário de música não encontrado.");
       }

       return Ok(art);
   }
   [HttpGet("buscar-todoscomentariomusica/{codmusica}")]
public async Task<ActionResult<IEnumerable<ComentarioMusica>>> BuscarTodosComentarioMusica(int codmusica)
{
    var sql = @"
SELECT m.*
FROM Comentario_musica m
WHERE codmusica = {0}";

    var comunidades = await _context.ComentarioMusicas
        .FromSqlRaw(sql, codmusica)
        .AsNoTracking()
        .ToListAsync();

    if (comunidades == null || comunidades.Count == 0)
    {
        return NotFound("Comentário de músicas n existem.");
    }

    return Ok(comunidades);
}
[HttpGet("buscar-todoscomentariomusicaporusuario/{codusu}")]
public async Task<ActionResult<IEnumerable<ComentarioMusica>>> BuscarTodosComentarioMusicaPorUsuario(int codusu)
{
    var sql = @"
SELECT m.*
FROM Comentario_Musica m
WHERE codusuario = {0}";

    var comunidades = await _context.ComentarioMusicas
        .FromSqlRaw(sql, codusu)
        .AsNoTracking()
        .ToListAsync();

    if (comunidades == null || comunidades.Count == 0)
    {
        return NotFound("Comentário de músicas n existem.");
    }

    return Ok(comunidades);
}
    }
}



