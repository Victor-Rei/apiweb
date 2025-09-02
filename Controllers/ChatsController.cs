using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatsController: ControllerBase
    {
        private readonly AppDbContext _context;

        public ChatsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-chat")]
        public async Task<IActionResult> InserirChat(Chat chat)
        {
            var nomeParam = new SqlParameter("@nomechat", chat.Nome);
            var codParam = new SqlParameter("@codcomunidade",chat.CodComunidade );

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirChat @codcomunidade,@nomechat",
                  codParam,nomeParam
            );
            return Ok("Chat inserido no banco.");
        }

        [HttpDelete("deletar-chat/{id}")]
        public async Task<IActionResult> DeletarChat(int id)
        {
            var codParam = new SqlParameter("@codchat", id);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarChat @codchat",
                  codParam
            );
            return Ok("Chat deletado do banco.");
        }
        [HttpPut("alterar-chat/{id}")]
        public async Task<IActionResult> AlterarChat(int id,Chat chat)
        {
            var codParam = new SqlParameter("@codchat",id);
            var nomeParam = new SqlParameter("@nomechat", chat.Nome);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarchat @codchat,@nomechat",
                codParam,nomeParam
               );
            return Ok("Chat alterado no banco.");
        }

    }
}
