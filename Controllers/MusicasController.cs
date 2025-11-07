using DBheartzAPI.Data;
using DBheartzAPI.DTO;
using DBheartzAPI.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.X86;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MusicasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-musica")]
        public async Task<IActionResult> InserirMusica(Musica dto)
        {
            var nomeParam = new SqlParameter("@nomemus", dto.Nome);
            var avalParam = new SqlParameter("@avaliacao", dto.Avaliacao);
            var codParam = new SqlParameter("@codalbum", dto.CodAlbum);
            var duraParam = new SqlParameter("@duracao", dto.Duracao);
            var letraParam = new SqlParameter("@letra", dto.Letra);
            var idiomaParam = new SqlParameter("@idioma", dto.Idioma);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirMusica  @codalbum,@nomemus,@letra,@idioma,@duracao,@avaliacao",
                codParam, nomeParam, letraParam ,idiomaParam, duraParam, avalParam
            );
            return Ok("Música inserida no banco.");
        }

        [HttpPut("alterar-musica/{id}")]
        public async Task<IActionResult> AtualizarMusica( int id, Musica dto)
        {
            var nomeParam = new SqlParameter("@nomemus", dto.Nome);
            var avalParam = new SqlParameter("@avaliacao", dto.Avaliacao);
            var duraParam = new SqlParameter("@duracao", dto.Duracao);
            var letraParam = new SqlParameter("@letra", dto.Letra);
            var idiomaParam = new SqlParameter("@idioma", dto.Idioma);
            var codParam = new SqlParameter("@codmus", id);


            await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarMusica @codmus, @nomemus,@duracao,@letra,@avaliacao",
                codParam, nomeParam, duraParam, letraParam, avalParam
            );
            return Ok("Música atualizada no banco.");
        }
        [HttpDelete("deletar-musica/{id}")]
        public async Task<IActionResult> DeletarMusica(int id)
        {
            var codParam = new SqlParameter("@codmus", id);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarMusica @codmus",
                codParam
            );
            return Ok("Música deletada do banco.");
        }
         [HttpGet("buscar-musica/{id}")]
 public async Task<ActionResult<IEnumerable<Musica>>> BuscarMusica(int id)
 {
     var ms = await _context.Musicas
.Where(a => a.CodMusica == id)
.Select(a => new Musica
{
    CodMusica = a.CodMusica,
    Nome = a.Nome,
    Letra = a.Letra,
    Avaliacao = a.Avaliacao,
    Idioma = a.Idioma,
    Duracao = a.Duracao,
    CodAlbum = a.CodAlbum,
    DataCriacao = a.DataCriacao
})
.FirstOrDefaultAsync();

     if (ms == null)
     {
         return NotFound("Música não encontrada.");
     }

     return Ok(ms);
 }
    [HttpGet("count")]
   public async Task<ActionResult<int>> GetTotalMusicas()
   {
       int count = await _context.Artistas
.FromSqlRaw("SELECT * FROM musica") // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    [HttpGet("buscar-todosmusica")]
 public async Task<ActionResult<IEnumerable<Musica>>> BuscarTodosMusica()
 {
     var sql = @"
 SELECT m.*
 FROM musica m";

     var comunidades = await _context.Musicas
         .FromSqlRaw(sql)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Músicas n existem.");
     }

     return Ok(comunidades);
 }
    }
}



