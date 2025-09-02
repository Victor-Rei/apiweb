using DBheartzAPI.Data;
using DBheartzAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MuraisController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MuraisController(AppDbContext context) {
            _context = context;
        }
        [HttpPost("inserir-mural/{codartista}")] 
        public async Task<IActionResult> InserirMural(int codartista) 
        {
            var codParam = new SqlParameter("@codartista", codartista);
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirMural @codartista",
                codParam
                );
            return Ok("Mural inserido no banco.");
        }
        
    }
}
