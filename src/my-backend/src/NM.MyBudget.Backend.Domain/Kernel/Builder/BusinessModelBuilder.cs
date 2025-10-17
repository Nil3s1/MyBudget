using NM.MyBudget.Backend.Domain.Kernel.Models;

namespace NM.MyBudget.Backend.Domain.Kernel.Builder
{
    public abstract class BusinessModelBuilder<T> : IBuilder<T> where T : IBusinessModel
    {
        public abstract T Build();
    }
}