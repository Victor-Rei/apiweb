using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MensagemChatsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MensagemChatsController (AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-mensagemchat/{codusu}/{codchat}")]
        public async Task<IActionResult> InserirMensagemChat(MensagemChat dto, int codusu, int codchat)
        {
            var codUsuParam = new SqlParameter("@codusu",codusu);
            var codChat = new SqlParameter("@codchat", codchat);
            var conteudoParam = new SqlParameter("@conteudo", dto.Conteudo);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirMensagemChat @codusu,@codchat,@conteudo",
                codUsuParam,codChat,conteudoParam
                );
            return Ok("Mensagem de chat inserida no banco.");
        }
        [HttpDelete("deletar-mensagem/{codmensagemchat}")]
        public async Task<IActionResult> DeletarMensagemChat (int codmensagemchat)
        {
            var codmenParam = new SqlParameter("@codmensagem", codmensagemchat);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarMensagemChat @codmensagem", codmenParam
                );
            return Ok("Mensagem de chat deletada do banco");
        }

   [HttpGet("buscar-mensagemchat/{id}")]
   public async Task<ActionResult<IEnumerable<MensagemChat>>> BuscarMensagemChat(int id)
   {
       var sql = "SELECT * FROM mensagem_chat WHERE codmensagemchat = {0}";

       var rp = await _context.MensagemChats
           .FromSqlRaw(sql,id)
           .AsNoTracking()
           .FirstOrDefaultAsync();
       if (rp == null)
       {
           return NotFound("Mensagem de chat não encontrada.");
       }

       return Ok(rp);
   }
     [HttpGet("buscar-mensagemchat2/{id}")]
 public async Task<ActionResult<IEnumerable<MensagemMural>>> BuscarMensagemChat2(int id)
 {
     // var com = await _context.Set<MensagemMural>().FromSqlRaw("SELECT * FROM mensagem_mural WHERE codmural = (SELECT codmural FROM mural WHERE codartista = {0})", id).FirstOrDefaultAsync();

     var sql = @"
 SELECT m.*
 FROM mensagem_chat m
 INNER JOIN chat c ON m.codchat = c.codchat
 INNER JOIN comunidade d ON d.codcomunidade = c.codcomunidade
 WHERE d.codcomunidade = {0}";

     var com = await _context.MensagemChats
         .FromSqlRaw(sql, id)
         .AsNoTracking()
         .ToListAsync();

     if (com == null)
     {
         return NotFound("Mensagens de chat não encontrada.");
     }

     return Ok(com);
 }
  [HttpGet("buscar-ultimamensagemchat/{id}")]
 public async Task<ActionResult<IEnumerable<MensagemMural>>> BuscarUltimaMensagemChat(int id)
 {
     var sql = @"
 SELECT TOP 1 m.*
 FROM mensagem_chat m
 INNER JOIN chat c ON m.codchat = c.codchat
 INNER JOIN comunidade d ON d.codcomunidade = c.codcomunidade
 WHERE d.codcomunidade = {0}
 ORDER BY codmensagemchat DESC";

     var com = await _context.MensagemChats
         .FromSqlRaw(sql, id)
         .AsNoTracking()
         .FirstOrDefaultAsync();

     if (com == null)
     {
         return NotFound("Mensagens de chat não encontrada.");
     }

     return Ok(com);
 }
    }
}




