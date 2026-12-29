using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.entity;
using clinicSystem.reposatories.Base;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace clinicSystem.reposatories.Classes
{
    public class DoctorRepo : IDoctorRepo
    {
        private ClinicDbContext _context;
        private DbSet<Doctor> _set;

        public DoctorRepo(ClinicDbContext context)
        {
            _context = context;
            _set = _context.Set<Doctor>();
        }
        public async Task<IEnumerable<Doctor>> GetAllDoctorsDataAsync(CancellationToken ct)
        {
            return await _set.AsNoTracking().Include(x => x.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor> GetDoctorById(int id, CancellationToken ct)
        {
            return await _set.Include(x => x.Clinic).SingleOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<bool> IsDoctorExits(string phone, CancellationToken ct)
        {
            return await _set.AnyAsync(x => x.Phone == phone);
        }
    }
}