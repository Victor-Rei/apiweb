using DBheartzAPI.Data;
using DBheartzAPI.DTO;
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
    public class QuizesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public QuizesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-quiz/{codfunc}")]
        public async Task<IActionResult> InserirQuiz(Quiz dto, int codfunc)
        {
            var codParam = new SqlParameter("@codfunc", codfunc);
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var tipoParam = new SqlParameter("@tipo", dto.Tipo);
            var descParam = new SqlParameter("@desc", dto.Descricao);
            var fotoParam = new SqlParameter("@foto", dto.Foto);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirQuiz @codfunc,@nome,@desc,@tipo,@foto",
                codParam, nomeParam, descParam, tipoParam, fotoParam
              );
            return Ok("Quiz inserido no banco");
        }

        [HttpPut("alterar-quiz/{codquiz}")]
        public async Task<IActionResult> AlterarQuiz(Quiz dto, int codquiz)
        {
            var codParam = new SqlParameter("@codquiz", codquiz);
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var tipoParam = new SqlParameter("@tipo", dto.Tipo);
            var descParam = new SqlParameter("@desc", dto.Descricao);
            var fotoParam = new SqlParameter("@foto", dto.Foto);

             await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarQuiz @codquiz,@nome,@desc,@tipo,@foto",
                codParam, nomeParam, descParam, tipoParam, fotoParam
              );
            return Ok("Quiz atualizado no banco");
        }

        [HttpDelete("deletar-quiz/{codquiz}")]
        public async Task<IActionResult> DeletarQuiz(int codquiz)
        {
            var codParam = new SqlParameter("@codquiz", codquiz);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarQuiz @codquiz",
                codParam
              );
            return Ok("Quiz deletado do banco");
        }
        [HttpPut("alterar-pontuacao/{codusu}")]
        public async Task<IActionResult> AlterarPontuacao(int codusu,UsuarioDTO dto)
        {
            var codParam = new SqlParameter("@codusu", codusu);
            var ponParam = new SqlParameter("@pon", dto.Ponto);
            await _context.Database.ExecuteSqlRawAsync(
               "EXEC atualizarPontuacao @codusu,@pon",
               codParam,ponParam
             );
            return Ok("Pontuação atualizada no banco");
        }
         [HttpGet("buscar-quiz/{id}")]
 public async Task<ActionResult<IEnumerable<Quiz>>> BuscarQuiz(int id)
 {
     var qz = await _context.Quizes
.Where(a => a.CodQuiz == id)
.Select(a => new Quiz
{
    CodQuiz = a.CodQuiz,
    Nome = a.Nome,
    Tipo = a.Tipo,
    CodFunc = a.CodFunc,
    DataCriacao = a.DataCriacao,
    Foto = a.Foto,
    Descricao = a.Descricao
})
.FirstOrDefaultAsync();

     if (qz == null)
     {
         return NotFound("Quiz não encontrado.");
     }

     return Ok(qz);
 }
  [HttpGet("buscar-todosquiz")]
 public async Task<ActionResult<IEnumerable<Quiz>>> BuscarTodosQuiz()
 {
     var sql = @"
 SELECT m.*
 FROM quiz m";

     var comunidades = await _context.Quizes
         .FromSqlRaw(sql)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("Quizes n existem.");
     }

     return Ok(comunidades);
 }
    }
}



