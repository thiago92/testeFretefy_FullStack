using Fretefy.Test.Domain.DTOs;
using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.WebApi.Controllers
{
    [Route("api/regiao")]
    [ApiController]
    public class RegiaoController : ControllerBase
    {
        private readonly IRegiaoService _regiaoService;

        public RegiaoController(IRegiaoService regiaoService)
        {
            _regiaoService = regiaoService;
        }

        [HttpGet]
        public IActionResult List()
        {
            var regioes = _regiaoService.List();
            return Ok(regioes);
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var regiao = _regiaoService.Get(id);
            if (regiao == null) return NotFound();
            return Ok(regiao);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Regiao regiao)
        {
            try
            {
                var createdRegiao = _regiaoService.Create(regiao);
                return CreatedAtAction(nameof(Get), new { id = createdRegiao.Id }, createdRegiao);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Regiao regiao)
        {
            if (id != regiao.Id)
                return BadRequest("ID mismatch");

            try
            {
                var updatedRegiao = _regiaoService.Update(regiao);
                return Ok(updatedRegiao);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var result = _regiaoService.Delete(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPost("activate")]
        public IActionResult Activate([FromBody] BulkUpdateRequest request)
        {
            if (request?.Ids == null)
                return BadRequest("Nenhum ID fornecido");

            var result = _regiaoService.ActivateRegioes(request.Ids);
            return Ok(new { Success = result, Message = "Regiões ativadas com sucesso" });
        }

        [HttpPost("deactivate")]
        public IActionResult Deactivate([FromBody] BulkUpdateRequest request)
        {
            if (request?.Ids == null)
                return BadRequest("Nenhum ID fornecido");

            var result = _regiaoService.DeactivateRegioes(request.Ids);
            return Ok(new { Success = result, Message = "Regiões desativadas com sucesso" });
        }
    }
}