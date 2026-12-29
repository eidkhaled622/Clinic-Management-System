using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.DTO.doctor;
using clinicSystem.reposatories.Base;
using clinicSystem.reposatories.Classes;
using clinicSystem.Services.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace clinicSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private IDoctorInterface _doctorService;

        public DoctorsController(IDoctorInterface doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAllDoctors(CancellationToken ct)
        {
            var doctors = await _doctorService.getAllAsync(ct);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetSingleDoctor(int id, CancellationToken ct)
        {
            var doctors = await _doctorService.getById(id, ct);
            return Ok(doctors);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> CreateDoctor(DoctorModificationDto doctor, CancellationToken ct)
        {
            var createdDoctor = await _doctorService.CreateAsync(doctor, ct);
            if (createdDoctor is null)
            {
                return NotFound();
            }
            return CreatedAtAction(nameof(GetSingleDoctor), new { Id = createdDoctor.Id }, createdDoctor);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UpdateDoctor(int id, DoctorModificationDto doctor, CancellationToken ct)
        {
            var updatedDoctor = await _doctorService.UpdateAsync(id, doctor, ct);
            if (!updatedDoctor)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteDoctor(int id, CancellationToken ct)
        {
            var deletedDoctor = await _doctorService.DeleteAsync(id, ct);
            if (!deletedDoctor)
            {
                return NotFound();
            }
            return NoContent();
        }
    }

}