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
    public class DenunciasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DenunciasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-denuncia/{codnunciado}/{codnunciante}")]
        public async Task<IActionResult> InserirDenuncia(Denuncia dto, int codnunciado, int codnunciante )
        {
            var tipociaParam = new SqlParameter("@tipodenuncia", dto.TipoDenuncia);
            var tipocianteParam = new SqlParameter("@tipodenunciante", dto.TipoDenunciante);
            var codcianteParam = new SqlParameter("@codenunciante", codnunciante);
            var tipociadoParam = new SqlParameter("@tipodenunciado", dto.TipoDenunciado);
            var descParam = new SqlParameter("@desc", dto.Descricao);
            var codciadoParam = new SqlParameter("@codenunciado", codnunciado);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirDenuncia @codenunciado, @tipodenuncia,@desc,@tipodenunciante,@tipodenunciado,@codenunciante",
                codciadoParam, tipociaParam, descParam, tipocianteParam, tipociadoParam, codcianteParam
            );
            return Ok("Denúncia inserida no banco.");
        }

        [HttpDelete("deletar-denuncia/{id}")]
        public async Task<IActionResult> DeletarDenuncia(int id)
        {
            var codParam = new SqlParameter("@codenuncia", id);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarDenuncia @codenuncia",
                codParam
            );
            return Ok("Denúncia deletada do banco.");
        }

    }

}

