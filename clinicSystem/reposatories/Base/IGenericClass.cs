using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace clinicSystem.reposatories.Base
{
    public interface IGenericClass<T> where T : class
    {
        Task<IEnumerable<T>> getAllAsync(CancellationToken ct = default);
        Task<T> getByIdAsync(int Id, CancellationToken ct = default);
        Task<int> addAsync(T entity, CancellationToken ct = default);
        Task<int> UpdateAsync(T entity, CancellationToken ct = default);
        Task<int> DeleteAsync(T entity, CancellationToken ct = default);


    }
}