using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicaFavoritosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MusicaFavoritosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-musicafavorito/{codmusica}/{codusu}")]
        public async Task<IActionResult> InserirMusicaFavorito(int codmusica, int codusu)
        {
            var codmusicaParam = new SqlParameter("@codmusica", codmusica);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT INTO musica_favorito(codusuario,codmusica) VALUES (@codusu,@codmusica)",
                codusuParam, codmusicaParam
                );
            return Ok("Registro de usuário favoritando uma musica inserido no banco.");
            
        }
        [HttpDelete("deletar-musicafavorito/{codmusica}/{codusu}")]
        public async Task<IActionResult> DeletarMusicaFavorito(int codmusica, int codusu)
        {
            var codmusicaParam = new SqlParameter("@codmusica", codmusica);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM musica_favorito WHERE codmusica =  @codmusica AND codusuario = @codusu",
                codmusicaParam, codusuParam
                );
            return Ok("Registro de usuário favoritando uma musica deletado do banco.");
        }
         [HttpGet("buscar-musicafavorito/{codUsu}")]
 public async Task<ActionResult<IEnumerable<MusicaFavorito>>> BuscarMusicaFavorito(int codUsu)
 {
     var sql = @"
 SELECT m.*
 FROM musica_favorito m
 WHERE m.codusuario = {0}";

     var comunidades = await _context.MusicaFavoritos
         .FromSqlRaw(sql, codUsu)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("O usuário não favoritou nenhuma música.");
     }

     return Ok(comunidades);
 }
    [HttpGet("count/{codmusica}")]
   public async Task<ActionResult<int>> GetTotalMusicaFavoritos(int codmusica)
   {
       int count = await _context.MusicaFavoritos
.FromSqlRaw("SELECT * FROM musica_favorito WHERE codmusica = {0} ", codmusica) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    [HttpGet("top3/musicas/{codArtista}")]
  public async Task<ActionResult<IEnumerable<Musica>>> GetTop3Musicas(int codArtista)
  {
      // 1. Script para obter apenas os IDs (códigos) das músicas Top 3
      var sqlQuery = @"
  SELECT TOP 3 M.codMusica /* <--- APENAS O ID DA MÚSICA */
  FROM Musica M
  LEFT JOIN musica_favorito MF ON M.codMusica = MF.codMusica
  LEFT JOIN album a ON a.codalbum = M.codalbum
  WHERE a.codArtista = {0}
  GROUP BY M.codMusica /* <--- AGRUPA APENAS PELO ID DA MÚSICA */
  ORDER BY COUNT(MF.codMusica) DESC";

      // Executa a query SQL e mapeia a coluna 'codMusica' para uma lista de int.
      var topIds = await _context.Musicas
          .FromSqlRaw(sqlQuery, codArtista)
          .Select(m => m.CodMusica) // <--- Garante que só o CodMusica está sendo mapeado
          .ToListAsync();

      if (!topIds.Any())
      {
          return NotFound("Nenhuma música popular encontrada para este artista.");
      }

      // --- 2. Continuar com a Etapa de JOIN/Projeção (código da resposta anterior) ---

      var topMusicasNaoOrdenadas = await _context.Musicas
          // 1. Filtra as Musicas pelos IDs encontrados
          .Where(m => topIds.Contains(m.CodMusica))

          // 2. Faz o JOIN com a tabela Album para pegar a foto
          .Join(_context.Albuns,
                musica => musica.CodAlbum,
                album => album.CodAlbum,
                (musica, album) => new Musica
                {
                    // Mapear todos os campos da Musica aqui
                    CodMusica = musica.CodMusica,
                    CodAlbum = musica.CodAlbum,
                    Nome = musica.Nome,
                    // ... outros campos ...

                    // ATRIBUIÇÃO CHAVE: Preenche o campo FotoCapaAlbum
                    FotoCapaAlbum = album.Foto
                })
          .AsNoTracking()
          .ToListAsync();

      // ---------------------------------------------------------------------------------

      // 3. Ordena os resultados na memória (C#)
      var topMusicas = topMusicasNaoOrdenadas
          .OrderBy(m => topIds.IndexOf(m.CodMusica))
          .ToList();

      return Ok(topMusicas);
  }
    }
}




