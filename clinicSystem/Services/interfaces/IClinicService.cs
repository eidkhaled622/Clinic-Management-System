using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.DTO.clinic;
using entity;

namespace clinicSystem.Services.interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> getAllAsync(CancellationToken ct = default);
        Task<ClinicDto?> getByIdAsync(int id, CancellationToken ct);
        Task<ClinicDto> createAsync(CreateClinicDto createClinicDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinic, CancellationToken ct = default);
        Task<bool> ChangeClinicStatusAsync(int id, ClinicChangeStatusDto Status, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
    }
}