using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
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
                "EXEC inserirCurtidaComentarioAlbum @codcomentarioalbum,@codusu",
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
    }
}
