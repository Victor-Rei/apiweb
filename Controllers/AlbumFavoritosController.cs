using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DBheartzAPI.Models;


namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlbumFavoritosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AlbumFavoritosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-albumfavorito/{codalbum}/{codusu}")]
        public async Task<IActionResult> InserirAlbumFavorito(int codalbum, int codusu)
        {
            var codalbumParam = new SqlParameter("@codalbum", codalbum);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirAlbumFavorito @codusu,@codalbum",
                codusuParam, codalbumParam
                );
            return Ok("Registro de usuário favoritando um álbum inserido no banco.");
        }
        [HttpDelete("deletar-albumfavorito/{codalbum}/{codusu}")]
        public async Task<IActionResult> DeletarAlbumFavorito(int codalbum, int codusu)
        {
            var codalbumParam = new SqlParameter("@codalbum", codalbum);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarAlbumFavorito @codalbum,@codusu",
                codalbumParam, codusuParam
                );
            return Ok("Registro de usuário favoritando um álbum deletado do banco.");
        }
         [HttpGet("buscar-albumfavorito/{codUsu}")]
 public async Task<ActionResult<IEnumerable<AlbumFavorito>>> BuscarAlbumFavorito(int codUsu)
 {
     var sql = @"
 SELECT m.*
 FROM album_favorito m
 WHERE m.codusuario = {0}";

     var comunidades = await _context.AlbumFavoritos
         .FromSqlRaw(sql, codUsu)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("O usuário não favoritou nenhum álbum.");
     }

     return Ok(comunidades);
 }
    [HttpGet("count/{codalbum}")]
   public async Task<ActionResult<int>> GetTotalAlbumFavoritos(int codalbum)
   {
       int count = await _context.AlbumFavoritos
.FromSqlRaw("SELECT * FROM album_favorito WHERE codalbum = {0} ", codalbum) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
     [HttpGet("top3/albuns/{codArtista}")]
  public async Task<ActionResult<IEnumerable<Album>>> GetTop3Albums(int codArtista)
  {
      // 1. Script para obter apenas os IDs (códigos) das músicas Top 3
      // A query ordena as músicas por contagem de favoritos e pega os 3 primeiros IDs.
      var sqlQuery = @"
  SELECT TOP 3 M.codalbum
  FROM album M
  LEFT JOIN album_favorito MF ON M.codalbum = MF.codalbum
  WHERE M.codArtista = {0}
  GROUP BY M.codalbum
  ORDER BY COUNT(MF.codalbum) DESC";

      // Executa a query SQL e traz a lista dos IDs mais votados para a memória (C#).
      var topIds = await _context.Albuns
          // Nota: O FromSqlRaw é executado no DbSet<album> apenas para acessar o banco, 
          // mas a query retorna apenas codalbum. O Select(m => m.Codalbum) é uma
          // forma de garantir que estamos extraindo apenas o int.
          .FromSqlRaw(sqlQuery, codArtista)
          .Select(m => m.CodAlbum)
          .ToListAsync();

      if (!topIds.Any())
      {
          return NotFound("Nenhuma música popular encontrada para este artista.");
      }

      // 2. Busca os detalhes completos das músicas Top 3 (Sem ordenação no SQL)
      // O Where(Contains) é traduzido eficientemente para um "WHERE IN (...)" no SQL.
      var topalbumsNaoOrdenadas = await _context.Albuns
          .Where(m => topIds.Contains(m.CodAlbum))
          .ToListAsync(); // <-- AVALIAÇÃO DO CLIENTE AQUI! A lista de músicas é carregada para a memória (C#).

      // 3. Ordena os resultados na memória (C#)
      // Agora podemos usar o IndexOf(), pois estamos usando LINQ to Objects.
      var topalbums = topalbumsNaoOrdenadas
          .OrderBy(m => topIds.IndexOf(m.CodAlbum))
          .ToList();

      return Ok(topalbums);
  }
    }
}





