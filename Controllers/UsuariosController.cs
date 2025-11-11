using DBheartzAPI.Data;
using DBheartzAPI.Models;
using DBheartzAPI.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace DBheartzAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("inserir-usuario")]
        public async Task<IActionResult> InserirUsuario([FromBody] UsuarioDTO dto)
        {
            /*
            // Segurança mínima: validação básica
            if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Senha))
            {
                return BadRequest("Nome e senha são obrigatórios.");
            }

            if (dto.Senha.Length > 10)
            {
                return BadRequest("A senha deve ter no máximo 10 caracteres.");
            }

            var nomeParam = new SqlParameter("@nomeusu", dto.Nome);
            var senhaParam = new SqlParameter("@senha", dto.Senha);
            var descParam = new SqlParameter("@descricao",dto.Descricao);
            var dataNascParam = new SqlParameter("@datanasc", dto.DataNascimento);
            var sexoParam = new SqlParameter("@sexo", dto.Sexo);
            var fotoParam = new SqlParameter("@foto", dto.Foto);
            var foneParam = new SqlParameter("@fone", dto.Fone);
            var emailParam = new SqlParameter("@email", dto.Email);


            await _context.Database.ExecuteSqlRawAsync(
                "EXEC inserirUsuario @nomeusu, @email,@senha,@fone,@datanasc,@sexo,@foto,@descricao",
                nomeParam, emailParam,senhaParam,foneParam,dataNascParam,sexoParam,fotoParam,descParam
            );

            return Ok("Usuário inserido com criptografia no banco.");
            */
            var connection = _context.Database.GetDbConnection();

            if (connection.State != System.Data.ConnectionState.Open)
                await connection.OpenAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = "EXEC inserirUsuario @nomeusu, @email, @senha, @fone, @datanasc, @sexo, @foto, @descricao";
            command.CommandType = System.Data.CommandType.Text;

            command.Parameters.Add(new SqlParameter("@nomeusu", dto.Nome));
            command.Parameters.Add(new SqlParameter("@email", dto.Email));
            command.Parameters.Add(new SqlParameter("@senha", dto.Senha));
            command.Parameters.Add(new SqlParameter("@fone", (object?)dto.Fone ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@datanasc", dto.DataNascimento));
            command.Parameters.Add(new SqlParameter("@sexo", (object?)dto.Sexo ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@foto", (object?)dto.Foto ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter("@descricao", (object?)dto.Descricao ?? DBNull.Value));

            var result = await command.ExecuteScalarAsync();
            var novoId = Convert.ToInt64(result);

            return Ok($"Usuário inserido com sucesso. ID: {novoId}");
        }
        [HttpPut("alterar-usuario/{id}")]
        public async Task<IActionResult> AlterarUsuario(UsuarioDTO dto,int id)
        {
            /*     var codParam = new SqlParameter("@codusu", id);
                 var nomeParam = new SqlParameter("@nomeusu", dto.Nome);
                 var senhaParam = new SqlParameter("@senha", dto.Senha);
                 var descParam = new SqlParameter("@descricao", dto.Descricao);
                 var fotoParam = new SqlParameter("@foto", dto.Foto);
                 var foneParam = new SqlParameter("@fone", dto.Fone);
                 var emailParam = new SqlParameter("@email", dto.Email);

                 await _context.Database.ExecuteSqlRawAsync(
                     "EXEC atualizarUsuario @codusu,@nomeusu,@email,@fone,@foto,@descricao",
                     codParam,nomeParam,emailParam,foneParam,fotoParam,descParam
                     );
                 return Ok("Usuário alterado no banco"); */
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC atualizarUsuario @codusuario, @nomeusuario, @email, @fone, @foto, @descricao",
                new SqlParameter("@codusuario", id),
                new SqlParameter("@nomeusuario", dto.Nome ?? (object)DBNull.Value),
                new SqlParameter("@email", dto.Email ?? (object)DBNull.Value),
                new SqlParameter("@fone", dto.Fone ?? (object)DBNull.Value),
                new SqlParameter("@foto", dto.Foto ?? (object)DBNull.Value),
                new SqlParameter("@descricao", dto.Descricao ?? (object)DBNull.Value)
            );

            return Ok("Usuário alterado no banco.");
        }
        [HttpDelete("deletar-usuario/{id}")]
        public async Task<IActionResult> DeletarUsuario(UsuarioDTO dto,int id) 
        {
            var codParam = new SqlParameter("@codusu", id);
            var senhaParam = new SqlParameter("@senha",dto.Senha);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC deletarUsuario @codusu,@senha",
                codParam,senhaParam
                );
            return Ok("Usuário deletado do banco");
        }
        [HttpPut("alterar-senha/{id}")]
        public async Task<IActionResult> AlterarSenha(UsuarioDTO dto, int id)
        {
            var codParam = new SqlParameter("@codusu", id);
            var senhaParam = new SqlParameter("@senhaanterior", dto.Senha);
            var senhatual = new SqlParameter("@senhanova",dto.SenhaAtual);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC alterarSenha @codusu,@senhaanterior,@senhanova",
                codParam, senhaParam,senhatual
                );
            return Ok("Senha alterado no banco");
        }

        [HttpPost("logar")]
        public async Task<ActionResult> Logar([FromBody] UsuarioDTO dto)
        {
            /*var senhaParam = new SqlParameter("@senha", dto.Senha);
            var nomeParam = new SqlParameter("@nome", dto.Nome);
            var logados = await _context.Database
               .SqlQueryRaw<UsuarioDTO>($"EXEC logar @nome,@senha,0",
                nomeParam,senhaParam
                )
                .ToListAsync();
              
            return Ok(logados); */
            using var command = _context.Database.GetDbConnection().CreateCommand();
            command.CommandText = "logar";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            var nomeParam = command.CreateParameter();
            nomeParam.ParameterName = "@nome";
            nomeParam.Value = dto.Nome ?? (object)DBNull.Value;
            command.Parameters.Add(nomeParam);

            var senhaParam = command.CreateParameter();
            senhaParam.ParameterName = "@senha";
            senhaParam.Value = dto.Senha ?? (object)DBNull.Value;
            command.Parameters.Add(senhaParam);

            var confirmaParam = command.CreateParameter();
            confirmaParam.ParameterName = "@confirma";
            confirmaParam.DbType = System.Data.DbType.Int32;
            confirmaParam.Direction = System.Data.ParameterDirection.Output;
            command.Parameters.Add(confirmaParam);

            await _context.Database.OpenConnectionAsync();

            try
            {
                await command.ExecuteNonQueryAsync();

                int confirma = (int)(confirmaParam.Value ?? 0);

                return Ok(confirma); // Retorna 1 para sucesso, 0 para falha
            }
            finally
            {
                await _context.Database.CloseConnectionAsync();
            }
        }
        [HttpPut("verificacao-email/{id}")]
        public async Task<IActionResult> VerificacaoEmail(UsuarioDTO dto, int id)
        {
                var codParam = new SqlParameter("@codusu", id);
            var codigoParam = new SqlParameter("@codigo", dto.Codigo);

            await _context.Database.ExecuteSqlRawAsync(
                     "EXEC atualizarVerificacaoEmail @codusu,@codigo",
                     codParam,codigoParam
                     );
                 return Ok("Email verificado no banco");
        }
        [HttpPut("deletar-verificacaoemail/{id}")]
        public async Task<IActionResult> DeletarVerificacaoEmail(UsuarioDTO dto, int id)
        {
            /*  var codParam = new SqlParameter("@codusu", id);
              var codigoParam = new SqlParameter("@codigo", dto.Codigo);
              using var command = _context.Database.GetDbConnection().CreateCommand();
              command.CommandText = "IF(\n(\r\nSELECT codigo FROM usuario\r\n WHERE codusuario = @codusuario\r\n ) = @codigo)\r\nBEGIN\r\nDELETE FROM usuario WHERE codusuario = @codusuario\r\nSET @sucesso = 1\r\nEND\r\nELSE\r\nBEGIN\r\nSET @sucesso = 0\r\nEND";
              var result = (int)(await command.ExecuteScalarAsync());

              await _context.Database.ExecuteSqlRawAsync(
                       "",
                       codParam, codigoParam
                       ); 
              return Ok(result); */
            var codParam = new SqlParameter("@codusuario", id);
            var codigoParam = new SqlParameter("@codigo", dto.Codigo);

            var sucessoParam = new SqlParameter("@sucesso", System.Data.SqlDbType.Int)
            {
                Direction = System.Data.ParameterDirection.Output
            };

            using var command = _context.Database.GetDbConnection().CreateCommand();
            command.CommandText = @"
    IF (
        (SELECT codigo FROM usuario WHERE codusuario = @codusuario) = @codigo
    )
    BEGIN
        UPDATE usuario set codigo = '000000'
        SET @sucesso = 1
    END
    ELSE
    BEGIN
        SET @sucesso = 0
    END
";

            command.Parameters.Add(codParam);
            command.Parameters.Add(codigoParam);
            command.Parameters.Add(sucessoParam);

            await _context.Database.OpenConnectionAsync();
            await command.ExecuteNonQueryAsync();
            await _context.Database.CloseConnectionAsync();

            int sucesso = (int)(sucessoParam.Value ?? 0);

            return Ok(sucesso);

        }
         [HttpGet("buscar-usuario/{id}")]
 public async Task<ActionResult<IEnumerable<UsuarioDTO>>> BuscarUsuario(int id)
 {
     var usu = await _context.Usuarios
.Where(a => a.CodUsuario == id)
.Select(a => new UsuarioDTO
{
    CodUsuario = a.CodUsuario,
    Nome = a.Nome,
    Email = a.Email,
    Sexo = a.Sexo,
    Ponto = a.Ponto,
    Foto = a.Foto,
    Fone = a.Fone,
    DataNascimento = a.DataNascimento,
    DataCriacao = a.DataCriacao,
    Codigo = a.Codigo,
    Descricao = a.Descricao
})
.FirstOrDefaultAsync();

     if (usu == null)
     {
         return NotFound("Usuário não encontrado.");
     }

     return Ok(usu);
 }
   [HttpPost("logar-usuario")]
  public async Task<IActionResult> LogarUsuario([FromBody] UsuarioDTO dto)
  {
      using var command = _context.Database.GetDbConnection().CreateCommand();
      command.CommandText = "logarEmail";
      command.CommandType = System.Data.CommandType.StoredProcedure;

      var nomeParam = command.CreateParameter();
      nomeParam.ParameterName = "@email";
      nomeParam.Value = dto.Email ?? (object)DBNull.Value;
      command.Parameters.Add(nomeParam);

      var senhaParam = command.CreateParameter();
      senhaParam.ParameterName = "@senha";
      senhaParam.Value = dto.Senha ?? (object)DBNull.Value;
      command.Parameters.Add(senhaParam);

      var confirmaParam = command.CreateParameter();
      confirmaParam.ParameterName = "@confirma";
      confirmaParam.DbType = System.Data.DbType.Int32;
      confirmaParam.Direction = System.Data.ParameterDirection.Output;
      command.Parameters.Add(confirmaParam);

      await _context.Database.OpenConnectionAsync();

      try
      {
          await command.ExecuteNonQueryAsync();

          int confirma = (int)(confirmaParam.Value ?? 0);

          return Ok(confirma); // Retorna 1 para sucesso, 0 para falha
      }
      finally
      {
          await _context.Database.CloseConnectionAsync();
      }
  }
    }
}


