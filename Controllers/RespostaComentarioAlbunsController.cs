using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RespostaComentarioAlbunsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RespostaComentarioAlbunsController(AppDbContext context)
        {
            _context = context;
        }

        // -----------------------------
        // POST → Inserir resposta
        // -----------------------------
        [HttpPost("inserir-resposta/{codcomentario}/{codusu}")]
        public async Task<IActionResult> InserirResposta(RespostaComentarioAlbum dto, int codcomentario, int codusu)
        {
            var sql = @"
                INSERT INTO resposta_comentario_album (codcomentarioalbum, codusuario, conteudo, datacriacao)
                VALUES (@codcomentarioalbum, @codusuario, @conteudo, GETDATE());
            ";

            var parametros = new[]
            {
                new SqlParameter("@codcomentarioalbum", codcomentario),
                new SqlParameter("@codusuario", codusu),
                new SqlParameter("@conteudo", dto.Conteudo)
            };

            await _context.Database.ExecuteSqlRawAsync(sql, parametros);

            return Ok("Resposta ao comentário inserida com sucesso.");
        }

        // -----------------------------
        // DELETE → Deletar resposta
        // -----------------------------
        [HttpDelete("deletar-resposta/{codresposta}")]
        public async Task<IActionResult> DeletarResposta(int codresposta)
        {
            var sql = @"DELETE FROM resposta_comentario_album WHERE codresposta = @codresposta";

            var parametros = new[]
            {
                new SqlParameter("@codresposta", codresposta)
            };

            await _context.Database.ExecuteSqlRawAsync(sql, parametros);

            return Ok("Resposta deletada com sucesso.");
        }

        // -----------------------------
        // GET → Buscar resposta específica
        // -----------------------------
        [HttpGet("buscar-resposta/{id}")]
        public async Task<IActionResult> BuscarResposta(int id)
        {
            var sql = @"SELECT * FROM resposta_comentario_album WHERE codresposta = {0}";

            var resposta = await _context.RespostaComentarioAlbuns
                .FromSqlRaw(sql, id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (resposta == null)
                return NotFound("Resposta não encontrada.");

            return Ok(resposta);
        }

        // -----------------------------
        // GET → Buscar todas respostas de um comentário
        // -----------------------------
        [HttpGet("buscar-respostas-comentario/{codcomentario}")]
        public async Task<IActionResult> BuscarRespostasComentario(int codcomentario)
        {
            var sql = @"SELECT * FROM resposta_comentario_album WHERE codcomentarioalbum = {0}";

            var respostas = await _context.RespostaComentarioAlbuns
                .FromSqlRaw(sql, codcomentario)
                .AsNoTracking()
                .ToListAsync();

            if (respostas == null || respostas.Count == 0)
                return NotFound("Nenhuma resposta encontrada para este comentário.");

            return Ok(respostas);
        }

        // -----------------------------
        // GET → Buscar todas respostas feitas por um usuário
        // -----------------------------
        [HttpGet("buscar-respostas-usuario/{codusuario}")]
        public async Task<IActionResult> BuscarRespostasUsuario(int codusuario)
        {
            var sql = @"SELECT * FROM resposta_comentario_album WHERE codusuario = {0}";

            var respostas = await _context.RespostaComentarioAlbuns
                .FromSqlRaw(sql, codusuario)
                .AsNoTracking()
                .ToListAsync();

            if (respostas == null || respostas.Count == 0)
                return NotFound("Este usuário não respondeu nenhum comentário de álbum.");

            return Ok(respostas);
        }
    }
}
