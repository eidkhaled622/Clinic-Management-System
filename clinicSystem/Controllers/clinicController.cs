using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.DTO.clinic;
using clinicSystem.Services.interfaces;
using entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;

namespace clinicSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class clinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;
        public clinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> getAll(CancellationToken ct)
        {
            var clinics = await _clinicService.getAllAsync(ct);
            return Ok(clinics);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.getByIdAsync(id, ct);

            if (clinic == null)
            {
                return NotFound();
            }

            return Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> Create([FromBody] CreateClinicDto createClinicDto, CancellationToken ct)
        {
            var clinic = await _clinicService.createAsync(createClinicDto, ct);
            if (clinic is null)
            {
                return NotFound();
            }
            return CreatedAtAction(nameof(GetById), new { Id = clinic.Id }, clinic);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _clinicService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ChangeStatus(int id, ClinicChangeStatusDto clinic, CancellationToken ct)
        {
            var result = await _clinicService.ChangeClinicStatusAsync(id, clinic, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Update(int id, UpdateClinicDto clinic, CancellationToken ct)
        {
            var result = await _clinicService.UpdateAsync(id, clinic, ct);
            return result ? NoContent() : NotFound();
        }
    }
}