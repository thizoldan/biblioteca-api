using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers
{
    [ApiController]
    [Route("info")]
    public class InfoController : ControllerBase
    {
        private readonly IConfiguration _config;
        public InfoController(IConfiguration config) => _config = config;

        [HttpGet]
        public IActionResult Get() => Ok(new
        {
            pod = Environment.MachineName,
            ambiente = _config["AMBIENTE"] ?? "local",
            versao = _config["VERSAO"] ?? "dev"
        });
    }
}
