using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MensagemArtistasController : ControllerBase

    {
        private readonly AppDbContext _context;

        public MensagemArtistasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-mensagemartista/{codartista}/{codusu}")]
        public async Task<IActionResult> InserirMensagemArtista(MensagemArtista dto, int codartista, int codusu)
        {
            var codParam = new SqlParameter("@codartista", codartista);
            var codusuParam = new SqlParameter("@codusu", codusu);
            var conteudoParam = new SqlParameter("@conteudo", dto.Conteudo);
            var avalParam = new SqlParameter("@aval", dto.Avaliacao);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirMensagemArtista @codartista,@codusu,@conteudo,@aval",
                codParam, codusuParam, conteudoParam, avalParam
              );
            return Ok("Mensagem de artista inserida no banco");
        }
        [HttpDelete("deletar-mensagemartista/{codmen}")]
        public async Task<IActionResult> DeletarMensagemArtista(int codmen)
        {
            var codParam = new SqlParameter("@codmensagem", codmen);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarMensagemArtista @codmensagem",
                codParam
              );
            return Ok("Mensagem de artista deletada do banco");
        }
         [HttpGet("buscar-todosmensagemartista/{codmen}")]
 public async Task<ActionResult<IEnumerable<MensagemArtista>>> BuscarTodosMensagemArtista(int codmen)
 {
     var sql = @"
 SELECT m.*
 FROM mensagem_artista m
 WHERE codartista = {0}";

     var comunidades = await _context.MensagemArtistas
         .FromSqlRaw(sql, codmen)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Mensagem de artistas n existem.");
     }

     return Ok(comunidades);
 }
  [HttpGet("buscar-todosmensagemartistaporusuario/{codusu}")]
 public async Task<ActionResult<IEnumerable<MensagemArtista>>> BuscarTodosMensagemArtistaPorUsuario(int codusu)
 {
     var sql = @"
 SELECT m.*
 FROM Mensagem_Artista m
 WHERE codusuario = {0}";

     var comunidades = await _context.MensagemArtistas
         .FromSqlRaw(sql, codusu)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Comentário de artistas n existem.");
     }

     return Ok(comunidades);
 }

    }
}


