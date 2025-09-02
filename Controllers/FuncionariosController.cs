using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DBheartzAPI.Data;
using DBheartzAPI.Models;
using DBheartzAPI.DTO;
using Humanizer;
using Microsoft.Data.SqlClient; // Necessário para SqlParameter

namespace DBheartzAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FuncionariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Funcionarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Funcionario>>> GetFuncionarios()
        {
            return await _context.Funcionarios.ToListAsync();
        }

        // GET: api/Funcionarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);

            if (funcionario == null)
            {
                return NotFound();
            }

            return funcionario;
        }

        // PUT: api/Funcionarios/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFuncionario(int id, Funcionario funcionario)
        {
            if (id != funcionario.Codfunc)
            {
                return BadRequest();
            }

            _context.Entry(funcionario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FuncionarioExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Funcionarios
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Funcionario>> PostFuncionario(FuncionarioDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Senha))
            {
                return BadRequest("Nome e Senha são obrigatórios.");
            }

            var funcionario = new Funcionario
            {
                Nome = dto.Nome,
                Senha = System.Text.Encoding.UTF8.GetBytes(dto.Senha), // converte a string pra byte[]
                Datacriacao = dto.Datacriacao
            };

            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFuncionario", new { id = funcionario.Codfunc }, funcionario);
        }

        // DELETE: api/Funcionarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuncionario(int id)
        {
            var funcionario = await _context.Funcionarios.FindAsync(id);
            if (funcionario == null)
            {
                return NotFound();
            }

            _context.Funcionarios.Remove(funcionario);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FuncionarioExists(int id)
        {
            return _context.Funcionarios.Any(e => e.Codfunc == id);
        }

        [HttpPost("inserir-funcionario")]
        public async Task<IActionResult> InserirFuncionarioCriptografado([FromBody] FuncionarioDTO dto)
        {
            // Segurança mínima: validação básica
            if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Senha))
            {
                return BadRequest("Nome e senha são obrigatórios.");
            }

            if (dto.Senha.Length > 10)
            {
                return BadRequest("A senha deve ter no máximo 10 caracteres.");
            }

            var nomeParam = new SqlParameter("@nomefunc", dto.Nome);
            var senhaParam = new SqlParameter("@senha", dto.Senha);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirFuncionario @nomefunc, @senha",
                nomeParam, senhaParam
            );

            return Ok("Funcionário inserido com criptografia no banco.");
        }

        [HttpDelete("deletar-funcionario/{id}")]
        public async Task<IActionResult> DeleteFuncionarioViaProcedure(int id)
        {
            var param = new SqlParameter("@codfunc", id);

            int result = await _context.Database.ExecuteSqlRawAsync("EXEC deletarFuncionario @codfunc", param);

            if (result == 0)
            {
                return NotFound("Funcionário não encontrado ou já excluído.");
            }

            return NoContent();
        }
        [HttpPut("alterar-funcionario/{id}")]
        public async Task<IActionResult> AtualizarFuncionarioViaProcedure(int id, [FromBody] FuncionarioDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Senha))
            {
                return BadRequest("Nome e senha são obrigatórios.");
            }

            if (dto.Senha.Length > 10)
            {
                return BadRequest("A senha deve ter no máximo 10 caracteres.");
            }

            var codParam = new SqlParameter("@codfuncionario", id);
            var nomeParam = new SqlParameter("@nomefuncionario", dto.Nome);
            var senhaParam = new SqlParameter("@senha", dto.Senha);

            int result = await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarFuncionario @codfuncionario, @nomefuncionario, @senha",
                codParam, nomeParam, senhaParam
            );

            if (result == 0)
            {
                return NotFound("Funcionário não encontrado.");
            }

            return Ok("Funcionário atualizado com sucesso via procedure.");
        }
    }
}
