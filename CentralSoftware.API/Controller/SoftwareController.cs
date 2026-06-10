using CentralSoftware.Application.Contract;
using CentralSoftware.Application.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CentralSoftware.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoftwaresController : ControllerBase
    {
        private readonly ISoftwareService _service;

        public SoftwaresController(ISoftwareService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var list = await _service.GetTodosSoftwaresAsync();

                return Ok(list);
            }
            catch
            {
                return StatusCode(500);
            }

        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var s = await _service.GetSoftwarePorIdAsync(id);
                if (s == null) return NotFound();
                return Ok(s);
            }
            catch
            {
                return StatusCode(500);
            }

        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CriarSoftwareDTO request)
        {
            try
            {
                var created = await _service.CriarSoftwareAsync(request);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch
            {
                return StatusCode(500);
            }

        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] UpdateSoftwareDTO request)
        {
            try
            {
                var updated = await _service.UpdateSoftwareAsync(id, request);
                if (updated == null) return NotFound();
                return Ok(updated);
            }
            catch
            {
                return StatusCode(500);
            }

        }

        [HttpPost("{id:guid}/versoes")]
        public async Task<IActionResult> AddVersao(Guid id, [FromBody] CriaVersaoDTO request)
        {
            try
            {
                var versao = await _service.AdicionaVersaoAsync(id, request.Versao);
                if (versao == null) return NotFound();
                return Ok(versao);
            }
            catch
            {
                return StatusCode(500);
            }

        }

        [HttpPost("{id:guid}/desativar")]
        public async Task<IActionResult> Desativar(Guid id)
        {
            try
            {
                var ok = await _service.DesativarSoftwareAsync(id);
                if (!ok) return NotFound();
                return NoContent();
            }
            catch
            {
                return StatusCode(500);
            }

        }
    }
}