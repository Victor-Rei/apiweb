using DBheartzAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtistaShowsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ArtistaShowsController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("inserir-artistashow/{codshow}/{codartista}")]
        public async Task<IActionResult> InserirArtistaShow(int codshow, int codartista)
        {
            var codshowParam = new SqlParameter("@codshow", codshow);
            var codartistaParam = new SqlParameter("@codartista", codartista);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirArtistaShow @codartista,@codshow",
                codartistaParam, codshowParam
                );
            return Ok("Registro de artista presente num show inserido no banco.");
        }
        [HttpDelete("deletar-artistashow/{codshow}/{codartista}")]
        public async Task<IActionResult> DeletarArtistaShow(int codshow, int codartista)
        {
            var codshowParam = new SqlParameter("@codshow", codshow);
            var codartistaParam = new SqlParameter("@codartista", codartista);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarArtistaShow @codartista,@codshow",
                codartistaParam, codshowParam
                );
            return Ok("Registro de artista presente num show deletado do banco.");
        }
    }
}
