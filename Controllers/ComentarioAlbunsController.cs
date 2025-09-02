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
    }
}
