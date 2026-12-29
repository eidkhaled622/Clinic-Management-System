using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.entity;

namespace clinicSystem.reposatories.Base
{
    public interface IDoctorRepo
    {
        Task<IEnumerable<Doctor>> GetAllDoctorsDataAsync(CancellationToken ct);
        Task<Doctor> GetDoctorById(int id, CancellationToken ct);
        Task<bool> IsDoctorExits(string phone, CancellationToken ct);
    }
}