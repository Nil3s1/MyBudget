namespace NM.MyBudget.Backend.Domain.Kernel.Models
{
    public class BusinessModel : IBusinessModel
    {
        public Guid Id { get; }
        public DateTime Created { get; }

        public BusinessModel()
        {
            this.Id = Guid.NewGuid();
            this.Created = DateTime.UtcNow;
        }
    }
}