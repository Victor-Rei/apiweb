using DBheartzAPI.Data;
using DBheartzAPI.DTO;
using DBheartzAPI.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioFotosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuarioFotosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("comprar-foto/{codfoto}/{codusu}")]
        public async Task<IActionResult> InserirUsuarioFoto(int codfoto, int codusu)
        {
            var codfotoParam = new SqlParameter("@codfoto", codfoto);
            var codusuParam = new SqlParameter("@codusu", codusu);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC comprarFoto @codusu, @codfoto",
                codusuParam, codfotoParam
            );
            return Ok("Registro de compra de foto inserido no banco.");
        }

        [HttpDelete("deletar-comprafoto/{codfoto}/{codusu}")]
        public async Task<IActionResult> DeletarUsuarioFoto(int codfoto, int codusu)
        {
            var codfotoParam = new SqlParameter("@codfoto", codfoto);
            var codusuParam = new SqlParameter("@codusu", codusu);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarCompraFoto @codusu,@codfoto",
                codusuParam, codfotoParam
            );
            return Ok("Registro de compra de foto deletado do banco.");
        }

    }
}
