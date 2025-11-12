using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowFavoritosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ShowFavoritosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-showfavorito/{codshow}/{codusu}")]
        public async Task<IActionResult> InserirShowFavorito(int codshow, int codusu)
        {
            var codshowParam = new SqlParameter("@codshow", codshow);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "INSERT INTO show_favorito(codusuario,codshow) VALUES (@codusu,@codshow)",
                codusuParam, codshowParam
                );
            return Ok("Registro de usuário favoritando um show inserido no banco.");
        }
        [HttpDelete("deletar-showfavorito/{codshow}/{codusu}")]
        public async Task<IActionResult> DeletarShowFavorito(int codshow, int codusu)
        {
            var codshowParam = new SqlParameter("@codshow", codshow);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM show_favorito WHERE codshow =  @codshow AND codusuario = @codusu",
                codshowParam, codusuParam
                );
            return Ok("Registro de usuário favoritando um show deletado do banco.");
        }
         [HttpGet("buscar-showfavorito/{codUsu}")]
 public async Task<ActionResult<IEnumerable<ShowFavorito>>> BuscarShowFavorito(int codUsu)
 {
     var sql = @"
 SELECT m.*
 FROM show_favorito m
 WHERE m.codusuario = {0}";

     var comunidades = await _context.ShowFavoritos
         .FromSqlRaw(sql, codUsu)
         .AsNoTracking()
         .ToListAsync();

     if (comunidades == null || comunidades.Count == 0)
     {
         return NotFound("O usuário não favoritou nenhum show.");
     }

     return Ok(comunidades);
 }
    [HttpGet("count/{codshow}")]
   public async Task<ActionResult<int>> GetTotalShowFavoritos(int codshow)
   {
       int count = await _context.ShowFavoritos
.FromSqlRaw("SELECT * FROM show_favorito WHERE codshow = {0} ", codshow) // precisa retornar entidades
.CountAsync();
       return Ok(count);
   }
    }
}


