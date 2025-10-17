using NM.MyBudget.Backend.Domain.Kernel.Models;

namespace NM.MyBudget.Backend.Domain.Kernel.Builder
{
    public interface IBuilder<T> where T : IBusinessModel
    {
        T Build();
    }
}