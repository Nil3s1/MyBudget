namespace NM.MyBudget.Backend.Domain.Kernel.Models
{
    public interface IBusinessModel
    {
        Guid Id { get; }
        DateTime Created { get; }
    }
}