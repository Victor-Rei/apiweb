using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurtidaComentarioShowsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CurtidaComentarioShowsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-curtidacomentarioShow/{codusu}/{codcomentarioShow}")]
        public async Task<IActionResult> InserirCurtidaComentarioShow(int codusu, int codcomentarioShow)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codcomentarioShow", codcomentarioShow);
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT curtida_comentario_show(codcomentarioshow,codusuario) VALUES (@codcomentarioShow,@codusu)",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de álbum inserida no banco.");
        }
        [HttpDelete("deletar-curtidacomentarioShow/{codusu}/{codcomentarioShow}")]
        public async Task<IActionResult> DeletarCurtidaComentarioShow(int codusu, int codcomentarioShow)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codcomentarioShow", codcomentarioShow);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarCurtidaComentarioShow @codcomentarioShow,@codusu",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de álbum deletada do banco.");
        }
        [HttpGet("buscar-todoscurtidacomentarioShow/{codcomentarioshow}")]
        public async Task<ActionResult<IEnumerable<CurtidaComentarioShow>>> BuscarTodosComentarioShow(int codcomentarioshow)
        {
            var sql = @"
        SELECT m.*
        FROM curtida_comentario_Show m
        WHERE codcomentarioShow = {0}";

            var comunidades = await _context.CurtidaComentarioShows
                .FromSqlRaw(sql, codcomentarioshow)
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

