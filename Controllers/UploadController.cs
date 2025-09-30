using Microsoft.AspNetCore.Mvc;

namespace DBheartzAPI.Controllers
{
    public class UploadController : ControllerBase
    {
        public class UploadDto
        {
            public string ImagemBase64 { get; set; }
        }

        [HttpPost("upload")]
        public IActionResult UploadImage([FromBody] UploadDto dto)
        {
            if (string.IsNullOrEmpty(dto.ImagemBase64))
                return BadRequest("Imagem inválida");

            var bytes = Convert.FromBase64String(dto.ImagemBase64);

            // Gerar nome único
            var nomeArquivo = $"{Guid.NewGuid()}.jpg";

            var path = Path.Combine("wwwroot/images", nomeArquivo);
            System.IO.File.WriteAllBytes(path, bytes);

            return Ok(new { url = $"/images/{nomeArquivo}" });
        }

    }
}
