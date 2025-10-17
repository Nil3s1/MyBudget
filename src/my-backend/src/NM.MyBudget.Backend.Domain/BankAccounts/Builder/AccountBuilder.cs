using NM.MyBudget.Backend.Domain.BankAccounts.Models;
using NM.MyBudget.Backend.Domain.Kernel.Builder;

namespace NM.MyBudget.Backend.Domain.BankAccounts.Builder
{

    public class AccountBuilder : BusinessModelBuilder<BankAccount>
    {
        private string? _iban;
        private string? _bic;
        private string? _bankName;
        private Guid _accountHolderId = Guid.Empty;
        private decimal _initialBalance;
        private uint _interest;
        private decimal _overdraftLimit;

        public AccountBuilder WithIban(string iban)
        {
            this._iban = iban ?? throw new ArgumentNullException(nameof(iban));
            return this;
        }

        public AccountBuilder WithBic(string bic)
        {
            this._bic = bic ?? throw new ArgumentNullException(nameof(bic));
            return this;
        }

        public AccountBuilder WithBankName(string bankName)
        {
            this._bankName = bankName ?? throw new ArgumentNullException(nameof(bankName));
            return this;
        }

        public AccountBuilder WithAccountHolderName(Guid id)
        {
            this._accountHolderId = id;
            return this;
        }

        public AccountBuilder WithInterest(uint interest)
        {
            this._interest = interest;
            return this;
        }

        public AccountBuilder WithOverdraftLimit(decimal limit)
        {
            this._overdraftLimit = limit;
            return this;
        }

        public AccountBuilder WithInitialBalance(decimal amount)
        {
            this._initialBalance = amount;
            return this;
        }

        public override BankAccount Build()
        {
            if (string.IsNullOrEmpty(this._iban))
            {
                throw new InvalidOperationException("IBAN must be provided.");
            }
            if (string.IsNullOrEmpty(this._bic))
            {
                throw new InvalidOperationException("BIC must be provided.");
            }
            if (string.IsNullOrEmpty(this._bankName))
            {
                throw new InvalidOperationException("Bank name must be provided.");
            }
            if (this._accountHolderId == Guid.Empty)
            {
                throw new InvalidOperationException("Account holder ID must be provided.");
            }

            var account = new BankAccount(
                this._iban,
                this._bic,
                this._bankName,
                this._accountHolderId,
                this._interest,
                this._overdraftLimit
            );

            var initialBooking = CreateInitialBalanceBooking(account);
            account.AddBooking(initialBooking);

            return account;
        }

        private Booking CreateInitialBalanceBooking(BankAccount account)
        {
            return new BookingBuilder(account)
                .WithBookingDate(DateTime.UtcNow)
                .WithCategory(new Category("Initial Balance", "Initial balance booking"))
                .WithDescription("Initial balance booking")
                .WithAmount(this._initialBalance)
                .Build();
        }
    }
}