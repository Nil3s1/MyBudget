using NM.MyBudget.Backend.Domain.Kernel.Models;
using NM.MyBudget.Backend.Domain.Kernel.Repsositories;

namespace NM.MyBudget.Backend.Domain.Kernel.Repositories
{
    public interface IReadWriteRepository<T> : IReadRepository<T> where T : IBusinessModel
    {
        Task AddAsync(T businessModel);
        Task UpdateAsync(T businessModel);
        Task DeleteAsync(Guid id);
    }
}
