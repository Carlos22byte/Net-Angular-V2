using Microsoft.AspNetCore.Mvc;

using API.Service.Dtos;

namespace REST.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PeliculaController : ControllerBase
    {
        private readonly IPeliculaService _service;
        public PeliculaController(IPeliculaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            //var result = await _service.GetAll();
            return Ok(await _service.GetAll());
        }

        // esta en IPeliculaService
        [HttpGet("buscar")]
        public async Task<IActionResult> Buscar(string nombre)
        {
            return Ok(await _service.BuscarName(nombre));
        }
    }
}
