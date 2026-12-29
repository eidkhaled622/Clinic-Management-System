using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using clinicSystem.reposatories.Base;
using Data;
using entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

namespace clinicSystem.reposatories.Classes
{
    public class GenericClass<T> : IGenericClass<T> where T : class
    {
        private ClinicDbContext _context;
        private DbSet<T> _set;

        public GenericClass(ClinicDbContext context)
        {
            _context = context;
            _set = _context.Set<T>();
        }
        public async Task<int> addAsync(T entity, CancellationToken ct = default)
        {
            _set.Add(entity);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<T>> getAllAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().ToListAsync(ct);
        }

        public async Task<T> getByIdAsync(int Id, CancellationToken ct = default)
        {
            return await _set.FindAsync(Id, ct);
        }

        public async Task<int> UpdateAsync(T entity, CancellationToken ct = default)
        {
            _set.Update(entity);
            return await _context.SaveChangesAsync(ct);
        }
    }
}