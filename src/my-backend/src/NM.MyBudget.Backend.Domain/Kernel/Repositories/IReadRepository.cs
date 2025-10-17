using NM.MyBudget.Backend.Domain.Kernel.Models;

namespace NM.MyBudget.Backend.Domain.Kernel.Repsositories
{
    public interface IReadRepository<T> where T : IBusinessModel
    {
        Task<T> GetByIdAsync(Guid id);
        public Task<IEnumerable<T>> GetAllForPersonAsync(Guid personId);
        Task<IEnumerable<T>> GetMultipleByIdAsync(params Guid[] ids);
        Task<IEnumerable<T>> GetAllAsync();
    }
}