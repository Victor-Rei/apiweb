using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurtidaComentarioMusicasController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CurtidaComentarioMusicasController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-curtidacomentarioMusica/{codusu}/{codcomentarioMusica}")]
        public async Task<IActionResult> InserirCurtidaComentarioMusica(int codusu, int codcomentarioMusica)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codcomentarioMusica", codcomentarioMusica);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirCurtidaComentarioMusica @codcomentarioMusica,@codusu",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de álbum inserida no banco.");
        }
        [HttpDelete("deletar-curtidacomentarioMusica/{codusu}/{codcomentarioMusica}")]
        public async Task<IActionResult> DeletarCurtidaComentarioMusica(int codusu, int codcomentarioMusica)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codcomentarioMusica", codcomentarioMusica);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarCurtidaComentarioMusica @codcomentarioMusica,@codusu",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de álbum deletada do banco.");
        }
        [HttpGet("buscar-todoscurtidacomentariomusica/{codcomentariomusica}")]
        public async Task<ActionResult<IEnumerable<CurtidaComentarioMusica>>> BuscarTodosComentarioMusica(int codcomentariomusica)
        {
            var sql = @"
        SELECT m.*
        FROM curtida_comentario_Musica m
        WHERE codcomentarioMusica = {0}";

            var comunidades = await _context.CurtidaComentarioMusicas
                .FromSqlRaw(sql, codcomentariomusica)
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
