using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace DBheartzAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ComentarioShowsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComentarioShowsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-comentarioShow/{codshow}/{codusu}")]
        public async Task<IActionResult> InserirComentarioShow(ComentarioShow dto, int codshow, int codusu)
        {
            var codParam = new SqlParameter("@codshow", codshow);
            var codusuParam = new SqlParameter("@codusu", codusu);
            var conteudoParam = new SqlParameter("@conteudo", dto.Conteudo);
            var avalParam = new SqlParameter("@aval", dto.Avaliacao);


            await _context.Database.ExecuteSqlRawAsync(
                "INSERT INTO comentario_show(codusuario,codShow,conteudo,avaliacao) VALUES (@codusu,@codshow,@conteudo,@aval)",
                codusuParam, codParam, conteudoParam, avalParam
              );
            return Ok("Mensagem de música inserida no banco");
        }
        [HttpDelete("deletar-comentarioShow/{codmen}")]
        public async Task<IActionResult> DeletarComentarioShow(int codmen)
        {
            var codParam = new SqlParameter("@codmensagem", codmen);
            await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM codcomentarioShow WHERE codcomentarioShow =  @codmensagem",
                codParam
              );
            return Ok("Mensagem de música deletada do banco");
        }
        [HttpGet("buscar-comentarioShow/{id}")]
        public async Task<ActionResult<IEnumerable<ComentarioShow>>> BuscarComentarioShow(int id)
        {
            var art = await _context.Set<ComentarioShow>().FromSqlRaw("SELECT * FROM comentario_Show WHERE codcomentarioShow = {0}", id).FirstOrDefaultAsync();

            if (art == null)
            {
                return NotFound("Comentário de música não encontrado.");
            }

            return Ok(art);
        }
        [HttpGet("buscar-todoscomentarioShow/{codshow}")]
        public async Task<ActionResult<IEnumerable<ComentarioShow>>> BuscarTodosComentarioShow(int codshow)
        {
            var sql = @"
        SELECT m.*
        FROM Comentario_Show m
        WHERE codshow = {0}";

            var comunidades = await _context.ComentarioShows
                .FromSqlRaw(sql, codshow)
                .AsNoTracking()
                .ToListAsync();

            if (comunidades == null || comunidades.Count == 0)
            {
                return NotFound("Comentário de shows n existem.");
            }

            return Ok(comunidades);
        }
         [HttpGet("buscar-todoscomentarioshowporusuario/{codusu}")]
 public async Task<ActionResult<IEnumerable<ComentarioShow>>> BuscarTodosComentarioShowPorUsuario(int codusu)
 {
     var sql = @"
 SELECT m.*
 FROM Comentario_Show m
 WHERE codusuario = {0}";

     var comunidades = await _context.ComentarioShows
         .FromSqlRaw(sql, codusu)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Comentário de shows n existem.");
     }

     return Ok(comunidades);
 }

    }
}

