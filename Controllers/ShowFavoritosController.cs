using DBheartzAPI.Data;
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
    }
}
