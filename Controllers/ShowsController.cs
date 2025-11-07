using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DBheartzAPI.Models;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ShowsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-show")]
        public async Task<IActionResult> InserirShow(Show dto)
        {
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var localParam = new SqlParameter("@local", dto.Local);
            var horarioParam = new SqlParameter("@horario", dto.Horario);
            var descricaoParam = new SqlParameter("@descricao", dto.Descricao);
            var fotoParam = new SqlParameter("@foto", dto.Foto);
            var dataParam = new SqlParameter("@dataShow", dto.DataShow);
                 
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirShow @nome,@dataShow,@descricao,@foto,@local,@horario",
                nomeParam, dataParam,descricaoParam,fotoParam,localParam ,horarioParam
                );
            return Ok("Show inserido no banco.");
        }

        [HttpPut("alterar-show/{codshow}")]
        public async Task<IActionResult> AlterarShow(Show dto,int codshow)
        {
            var codShowParam = new SqlParameter("@codshow",codshow);
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var localParam = new SqlParameter("@local", dto.Local);
            var horarioParam = new SqlParameter("@horario", dto.Horario);
            var descricaoParam = new SqlParameter("@descricao", dto.Descricao);
            var fotoParam = new SqlParameter("@foto", dto.Foto);
            var dataParam = new SqlParameter("@dataShow", dto.DataShow);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarShow @codshow,@nome,@dataShow,@descricao,@foto,@local,@horario",
                codShowParam,nomeParam, dataParam, descricaoParam, fotoParam, localParam, horarioParam
                );
            return Ok("Show alterado no banco.");
        }
        [HttpDelete("deletar-show/{codshow}")]
        public async Task<IActionResult> DeletarShow(int codshow)
        {
            var codshowParam = new SqlParameter("@codshow", codshow);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarShow @codshow",
                codshowParam
                );
            return Ok("Show deletado do banco.");
        }
        
      [HttpGet("buscar-show/{id}")]
    public async Task<ActionResult<IEnumerable<Show>>> BuscarShow(int id)
    {
        var show = await _context.Shows
   .Where(a => a.CodShow == id)
   .Select(a => new Show
   {
       CodShow = a.CodShow,
       Nome = a.Nome,
       Horario = a.Horario,
       Local = a.Local,
       Foto = a.Foto,
       DataShow = a.DataShow,
       Descricao = a.Descricao
   })
   .FirstOrDefaultAsync();

        if (show == null)
        {
            return NotFound("Usuário não encontrado.");
        }

        return Ok(show);
    }
       [HttpGet("count")]
   public async Task<ActionResult<int>> GetTotalShows()
   {
       int count = await _context.Shows
.FromSqlRaw("SELECT * FROM show") // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
       [HttpGet("buscar-todosshow")]
    public async Task<ActionResult<IEnumerable<Show>>> BuscarTodosShow()
    {
        var sql = @"
    SELECT m.*
    FROM show m";

        var comunidades = await _context.Shows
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





