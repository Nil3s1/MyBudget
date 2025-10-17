using NM.MyBudget.Backend.Domain.BankAccounts.Models;
using NM.MyBudget.Backend.Domain.Kernel.Repositories;

namespace NM.MyBudget.Backend.Domain.BankAccounts.Repositories
{
    public interface IBankAccountRepository : IReadWriteRepository<BankAccount>
    {
        
    }
}