using NM.MyBudget.Backend.Domain.BankAccounts.Enums;
using NM.MyBudget.Backend.Domain.Kernel.Models;

namespace NM.MyBudget.Backend.Domain.BankAccounts.Models
{
    public class Booking : BusinessModel
    {
        private uint _amountInCents;
        public BookingType BookingType { get; }
        public DateTime BookingDate { get; }
        public Category Category { get; set; }
        public string Description { get; }
        public BankAccount Account { get; internal set; }
        public BankAccount? CounterpartyAccount { get; }
        internal Booking(BookingType bookingType, DateTime bookingDate, uint amountInCents, Category category, string description, BankAccount account, BankAccount? counterpartyAccount = null)
            : base()
        {
            this._amountInCents = amountInCents;
            this.BookingType = bookingType;
            this.BookingDate = bookingDate;
            this.Category = category;
            this.Description = description;
            this.Account = account;
            this.CounterpartyAccount = counterpartyAccount;
        }
        public decimal GetAmount()
        {
            return this._amountInCents / 100m * (this.BookingType == BookingType.Expense ? -1 : 1);
        }
    }
}