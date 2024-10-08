using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using WebApiMovMens.DTO;
using WebApiMovMens.Interfaces.Clientes;
using WebApiMovMens.Service;

namespace WebApiMovMens.Controllers
{
    [ApiController]
    //[Route("[controller]")]
    [Route("webapimovmens")]
    public class ClientesController : ControllerBase
    {
        private readonly ILogger<ClientesController> _logger;
        private readonly TokenService _tokenService;
        private readonly ClientesInterface _Clientes;

        public ClientesController(ILogger<ClientesController> logger, TokenService tokenService, ClientesInterface Clientes)
        {
            _logger = logger;
            _tokenService = tokenService;
            _Clientes = Clientes;
        }

        [HttpPost]
        [Route("clientes")]
        [Authorize]
        public ActionResult PostClientes([FromBody] ClientesDTO clientes)
        {
            var cadastro = _Clientes.CadastrarClientes(clientes);
            if (cadastro.IsOk == false)
            {
                return BadRequest(new { Message = "Foram encontrados erros na requisição POST.", Exception = cadastro.Error });
            }
            else
            {
                return Ok(new { CODCFO = cadastro.Data.FirstOrDefault().CODCFO });
            }
        }

        [HttpGet]
        [Route("token")]
        public ActionResult AuthenticateAsync()
        {
            var token = _tokenService.GerarToken();
            if (token.IsOk == false)
            {
                return BadRequest(new { Message = "Foram encontrados erros na requisição POST.", Exception = token.Error });
            }
            else
            {
                return Ok(new { token = token.Data[0].ToString()});
            }
        }
    }
}
