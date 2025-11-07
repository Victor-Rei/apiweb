using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlbunsController :ControllerBase
    {

        private readonly AppDbContext _context;
        public AlbunsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-album")]
        public async Task<IActionResult> InserirAlbum(Album dto)
        {
            var avalParam = new SqlParameter("@avaliacao", dto.Avaliacao);
            var codParam = new SqlParameter("@codartista",dto.CodArtista);
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var generoParam = new SqlParameter("@genero", dto.GeneroMusical);
            var descricaoParam = new SqlParameter("@descricao", dto.Descricao);
            var fotoParam = new SqlParameter("@foto", dto.Foto);
            var dataParam = new SqlParameter("@datacriacao", dto.DataCriacao);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirAlbum @codartista,@nome,@descricao,@avaliacao,@foto,@genero,@datacriacao",
                codParam, nomeParam, descricaoParam, avalParam, fotoParam, generoParam,dataParam
                );
            return Ok("Álbum inserido no banco.");
        }

        [HttpPut("alterar-album/{codalbum}")]
        public async Task<IActionResult> AlterarAlbum(Album dto, int codalbum)
        {
            var codParam = new SqlParameter("@codalbum", codalbum);
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var avalParam = new SqlParameter("@avaliacao", dto.Avaliacao);
            var descricaoParam = new SqlParameter("@descricao", dto.Descricao);
            var fotoParam = new SqlParameter("@foto", dto.Foto);
            var dataParam = new SqlParameter("@datacriacao", dto.DataCriacao);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarAlbum @codalbum,@nome,@descricao,@avaliacao,@foto,@datacriacao",
                codParam, nomeParam, descricaoParam, avalParam ,fotoParam, dataParam 
                );
            return Ok("Álbum alterado no banco.");
        }
        [HttpDelete("deletar-album/{codalbum}")]
        public async Task<IActionResult> DeletarAlbum(int codalbum)
        {
            var codalbumParam = new SqlParameter("@codalbum", codalbum);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarAlbum @codalbum",
                codalbumParam
                );
            return Ok("Álbum deletado do banco.");
        }
          [HttpGet("buscar-album/{id}")]
  public async Task<ActionResult<IEnumerable<Album>>> BuscarAlbum(int id)
  {
      var alb = await _context.Albuns
 .Where(a => a.CodAlbum == id)
 .Select(a => new Album
 {
     CodAlbum = a.CodAlbum,
     Nome = a.Nome,
     CodArtista = a.CodArtista,
     Avaliacao = a.Avaliacao,
     Foto = a.Foto,
     DataCriacao = a.DataCriacao,
     Descricao = a.Descricao,
     GeneroMusical = a.GeneroMusical
 })
 .FirstOrDefaultAsync();

      if (alb == null)
      {
          return NotFound("Álbum não encontrado.");
      }

      return Ok(alb);
  }
   [HttpGet("count")]
 public async Task<ActionResult<int>> GetTotalAlbuns()
 {
     int total = await _context.Albuns.CountAsync();
     return Ok(total);
 }
  [HttpGet("buscar-todosalbum")]
 public async Task<ActionResult<IEnumerable<Album>>> BuscarTodosAlbum()
 {
     var sql = @"
 SELECT m.*
 FROM album m";

     var comunidades = await _context.Albuns
         .FromSqlRaw(sql)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Albuns n existem.");
     }

     return Ok(comunidades);
 }
  [HttpGet("buscar-todosalbum")]
 public async Task<ActionResult<IEnumerable<Album>>> BuscarTodosAlbum()
 {
     var sql = @"
 SELECT m.*
 FROM album m";

     var comunidades = await _context.Albuns
         .FromSqlRaw(sql)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Albuns n existem.");
     }

     return Ok(comunidades);
 }
    }
}





