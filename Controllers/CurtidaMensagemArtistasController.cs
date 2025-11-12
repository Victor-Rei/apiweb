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
    public class CurtidaMensagemArtistasController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CurtidaMensagemArtistasController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-curtidamensagemartista/{codusu}/{codmensagemartista}")]
        public async Task<IActionResult> InserirCurtidaMensagemArtista(int codusu, int codmensagemartista)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codmensagemartista", codmensagemartista);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirCurtidaMensagemArtista @codmensagemartista,@codusu",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de artista inserida no banco.");
        }
        [HttpDelete("deletar-curtidamensagemartista/{codusu}/{codmensagemartista}")]
        public async Task<IActionResult> DeletarCurtidaMensagemArtista(int codusu, int codmensagemartista)
        {
            var codUsuParam = new SqlParameter("@codusu", codusu);
            var codmensagemParam = new SqlParameter("@codmensagemartista", codmensagemartista);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarCurtidaMensagemArtista @codmensagemartista,@codusu",
                codmensagemParam, codUsuParam
                );
            return Ok("Curtida de mensagem de artista deletada do banco.");
        }
         [HttpGet("buscar-todoscurtidamensagemartista/{codmensagemartista}")]
 public async Task<ActionResult<IEnumerable<CurtidaMensagemArtista>>> BuscarTodosMensagemArtista(int codmensagemartista)
 {
     var sql = @"
 SELECT m.*
 FROM curtida_mensagem_artista m
 WHERE codmensagemartista = {0}";

     var comunidades = await _context.CurtidaMensagemArtistas
         .FromSqlRaw(sql, codmensagemartista)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Curtida de comentário de artistas n existem.");
     }

     return Ok(comunidades);
 }
    }
}

