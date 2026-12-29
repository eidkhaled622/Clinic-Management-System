using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using clinicSystem.Controllers;
using clinicSystem.DTO.doctor;
using clinicSystem.entity;
using clinicSystem.reposatories.Base;
using clinicSystem.reposatories.Classes;
using clinicSystem.Services.interfaces;

namespace clinicSystem.Services.Classes
{
    public class DoctorService : IDoctorInterface
    {
        private readonly IDoctorRepo _doctorRepo;
        private readonly IGenericClass<Doctor> _generic;
        private readonly IMapper _mapper;
        public DoctorService(IDoctorRepo doctorRepo, IMapper mapper, IGenericClass<Doctor> generic)
        {
            _mapper = mapper;
            _generic = generic;
            _doctorRepo = doctorRepo;
        }
        public async Task<IEnumerable<DoctorDto>> getAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepo.GetAllDoctorsDataAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto> getById(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetDoctorById(id, ct);
            if (doctor is null)
            {
                return null;
            }
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(DoctorModificationDto doctor, CancellationToken ct = default)
        {
            if (!await _doctorRepo.IsDoctorExits(doctor.Phone, ct))
            {
                return null;
            }
            else
            {
                var doctorEntity = _mapper.Map<Doctor>(doctor);
                await _generic.addAsync(doctorEntity, ct);
                return _mapper.Map<DoctorDto>(doctorEntity);
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _generic.getByIdAsync(id, ct);

            return doctor is null ? false : await _generic.DeleteAsync(doctor, ct) > 0;
        }

        public async Task<bool> UpdateAsync(int id, DoctorModificationDto UpdatedDoctor, CancellationToken ct = default)
        {
            var doctor = await _generic.getByIdAsync(id, ct);
            if (doctor is null)
            {
                return false;
            }
            _mapper.Map(UpdatedDoctor, doctor);
            return await _generic.UpdateAsync(doctor, ct) > 0;
        }
    }
}