using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DBheartzAPI.DTO;
using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtistasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ArtistasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-artista_grupo")] 
        public async Task<IActionResult> InserirArtista([FromBody] ArtistaDTO dto)
        {
            var nomeParam = new SqlParameter("@nomeart", dto.Nome);
            var senhaParam = new SqlParameter("@senha", dto.Senha);
            var descParam = new SqlParameter("@descricao", dto.Descricao);
            var genoParam = new SqlParameter("@genero", dto.GeneroMusical);
            var fotoParam = new SqlParameter("@foto", dto.Foto);
            var prodParam = new SqlParameter("@produtora", dto.Produtora);
            var emailParam = new SqlParameter("@email", dto.Email);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirArtista @nomeart,@descricao,@email,@senha,@produtora,@foto,@genero",
                nomeParam,descParam,emailParam,senhaParam,prodParam,fotoParam,genoParam
                );
            return Ok("Artista inserido no banco.");
        }
        [HttpPut("alterar-artista/{id}")]
        public async Task<IActionResult> AlterarArtista(ArtistaDTO dto,int id)
        {
            var codParam = new SqlParameter("@codartista",id);
            var nomeParam = new SqlParameter("@nomeart",dto.Nome);
            var descParam = new SqlParameter("@desc",dto.Descricao);
            var emailParam = new SqlParameter("@email",dto.Email);
            var prodParam = new SqlParameter("@produtora",dto.Produtora);
            var fotoParam = new SqlParameter("@foto",dto.Foto);
            var genoParam = new SqlParameter("@genero",dto.GeneroMusical);
            var senhaParam = new SqlParameter("@senha",dto.Senha);
             
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarArtista @codartista,@nomeart,@desc,@senha,@produtora,@foto,@genero",
                codParam,nomeParam,descParam,senhaParam,prodParam,fotoParam,genoParam
                );
            return Ok("Artista alterado no banco.");
        }
        [HttpDelete("deletar-artista/{id}")]
        public async Task<IActionResult> DeletarArtista(int id)
        {
            var penParam = new SqlParameter("@codusu",id);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarArtista @codusu",
                penParam
                );

            return Ok("Artista deletado no banco.");
        }
         [HttpGet("buscar-artista/{id}")]
 public async Task<ActionResult<IEnumerable<ArtistaDTO>>> BuscarArtista(int id)
 {
     var art = await _context.Set<Artista>().FromSqlRaw("SELECT * FROM artista_grupo WHERE CodArtista = {0}", id).FirstOrDefaultAsync();

  /*   var art = await _context.Artistas
.Where(a => a.CodArtista == id)
.Select(a => new ArtistaDTO
{
    CodArtista = a.CodArtista,
    Nome = a.Nome,
    Email = a.Email,
    GeneroMusical = a.GeneroMusical,
    Descricao = a.Descricao,
    Foto = a.Foto,
    Produtora = a.Produtora,
    DataCriacao = a.DataCriacao,
    Avaliacao = a.Avaliacao
})
.FirstOrDefaultAsync();*/

     if (art == null)
     {
         return NotFound("Artista não encontrado.");
     }

     return Ok(art);
 }
     [HttpGet("count")]
   public async Task<ActionResult<int>> GetTotalArtistas()
   {
       int count = await _context.Artistas
.FromSqlRaw("SELECT * FROM artista_grupo") // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
     [HttpGet("buscar-artista-por-musica/{id}")]
  public async Task<ActionResult<IEnumerable<ArtistaDTO>>> BuscarArtistaPorMusica(int id)
  {
      var art = await _context.Set<Artista>().FromSqlRaw("SELECT * FROM artista_grupo WHERE CodArtista = (SELECT codartista FROM album WHERE codalbum = (SELECT codalbum FROM musica WHERE codmusica = {0}) )", id).FirstOrDefaultAsync();

      if (art == null)
      {
          return NotFound("Artista não encontrado.");
      }

      return Ok(art);
  }
[HttpGet("buscar-todosartista")]
public async Task<ActionResult<IEnumerable<ArtistaDTO>>> BuscarTodosArtista()
{
    var sql = @"SELECT * FROM artista_grupo";

    var artistas = await _context.Artistas
        .FromSqlRaw(sql)
        .AsNoTracking()
        .ToListAsync();

    if (artistas == null || artistas.Count == 0)
    {
        return NotFound("Nenhum artista encontrado.");
    }

    var artistasDto = artistas.Select(a => new ArtistaDTO
    {
        CodArtista = a.CodArtista,
        Nome = a.Nome,
        Email = a.Email,
        GeneroMusical = a.GeneroMusical,
        Descricao = a.Descricao,
        Foto = a.Foto,
        Produtora = a.Produtora,
        DataCriacao = a.DataCriacao,
        Avaliacao = a.Avaliacao
    });

    return Ok(artistasDto);
}

    }
}









