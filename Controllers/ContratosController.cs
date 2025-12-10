using Microsoft.AspNetCore.Mvc;
using ProjectContratosApi.DTOs;
using ProjectContratosApi.Services;

namespace ProjectContratosApi.Controllers
{
    [ApiController]                                 
    [Route("api/[controller]")]
    public class ContratosController : ControllerBase
    {
        private readonly ContratoService _service;

        public ContratosController(ContratoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ContratoCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _service.Create(dto);
            return Created("", result);
        }
    }
}
