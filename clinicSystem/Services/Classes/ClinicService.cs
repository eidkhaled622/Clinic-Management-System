using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using clinicSystem.DTO.clinic;
using clinicSystem.reposatories.Base;
using clinicSystem.Services.interfaces;
using entity;

namespace clinicSystem.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericClass<Clinic> _clinicRepo;
        private readonly IMapper _mapper;

        public ClinicService(IGenericClass<Clinic> clinicRepo, IMapper mapper)
        {
            _clinicRepo = clinicRepo;
            _mapper = mapper;
        }

        public async Task<ClinicDto?> getByIdAsync(int id, CancellationToken ct)
        {
            var clinic = await _clinicRepo.getByIdAsync(id, ct);
            if (clinic is null)
            {
                return null;
            }
            return _mapper.Map<ClinicDto>(clinic);
        }
        public async Task<ClinicDto> createAsync(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
            var clinic = _mapper.Map<Clinic>(createClinicDto);
            var rows = await _clinicRepo.addAsync(clinic, ct);

            return rows == 0
                ? throw new InvalidOperationException("Clinic could not be created.")
                : _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var clinic = await _clinicRepo.getByIdAsync(id, ct);
            if (clinic is null)
            {
                return false;
            }
            var result = await _clinicRepo.DeleteAsync(clinic, ct);
            return result > 0;
        }

        public async Task<bool> ChangeClinicStatusAsync(int id, ClinicChangeStatusDto Status, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.getByIdAsync(id, ct);
            if (clinic is null)
            {
                return false;
            }
            clinic.IsActive = Status.IsActive;
            var result = await _clinicRepo.UpdateAsync(clinic, ct);
            return result > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinic, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.getByIdAsync(id, ct);
            if (clinic is null)
            {
                return false;
            }
            _mapper.Map(updateClinic, clinic);
            var result = await _clinicRepo.UpdateAsync(clinic, ct);
            return result > 0;
        }

        public async Task<IEnumerable<ClinicDto>> getAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepo.getAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }
    }
}