using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.DTO.doctor;

namespace clinicSystem.Services.interfaces
{
    public interface IDoctorInterface
    {
        Task<IEnumerable<DoctorDto>> getAllAsync(CancellationToken ct = default);
        Task<DoctorDto> getById(int id, CancellationToken ct = default);
        Task<DoctorDto> CreateAsync(DoctorModificationDto doctor, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, DoctorModificationDto UpdatedDoctor, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}