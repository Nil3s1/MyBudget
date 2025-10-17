using NM.MyBudget.Backend.Domain.BankAccounts.Builder;
using NM.MyBudget.Backend.Domain.BankAccounts.Enums;
using NM.MyBudget.Backend.Domain.Kernel.Models;

namespace NM.MyBudget.Backend.Domain.BankAccounts.Models
{
    public class BankAccount : BusinessModel
    {
        private IList<Booking> _bookings;
        public string Iban { get; }
        public string Bic { get; }
        public string BankName { get; }
        public Guid AccountHolderId { get; }
        public uint Interest { get; private set; }
        public decimal OverdraftLimit { get; private set; }
        public IReadOnlyCollection<Booking> Bookings => _bookings.ToList().AsReadOnly();

        internal BankAccount(string iban, string bic, string bankName, Guid accountHolderId, uint interest = 0, decimal overdraftLimit = 0)
        {
            this._bookings = [];
            this.Iban = iban;
            this.Bic = bic;
            this.BankName = bankName;
            this.AccountHolderId = accountHolderId;
            this.Interest = interest;
            this.OverdraftLimit = overdraftLimit;
        }
        public void UpdateInterest(uint newInterest)
        {
            this.Interest = newInterest;
        }
        public void UpdateOverdraftLimit(decimal newOverdraftLimit)
        {
            this.OverdraftLimit = newOverdraftLimit;
        }

        public void AddBooking(Booking booking)
        {
            ArgumentNullException.ThrowIfNull(booking);
            booking.Account ??= this;

            if (!this.IsBookingAssigned(booking))
            {
                throw new InvalidOperationException("Booking is not assigned to this bank account.");
            }
            if (!this.CheckIsEnoughBalance(booking))
            {
                throw new InvalidOperationException("Insufficient balance for this booking considering overdraft limit.");
            }
            
            this._bookings.Add(booking);
        }

        public BookingBuilder CreateBooking()
        {
            return new BookingBuilder(this);
        }

        /* public void RemoveBooking(Guid bookingId)
        {
            var booking = this._bookings.FirstOrDefault(b => b.Id == bookingId);
            if (booking != null)
            {
                this._bookings.Remove(booking);
            }
        } */

        public decimal GetBalance(bool includeOverdraft = false)
        {
            var balance = 0m + this._bookings.Sum(b => b.GetAmount());
            if (includeOverdraft)
            {
                balance += this.OverdraftLimit;
            }
            return balance;
        }

        public decimal GetBalanceAt(DateTime date)
        {
            return 0m + this._bookings
                .Where(b => b.BookingDate <= date)
                .Sum(b => b.GetAmount());
        }

        public decimal GetTotalExpenses()
        {
            return 0m + this._bookings
                .Where(b => b.BookingType == BookingType.Expense)
                .Sum(b => b.GetAmount());
        }

        public decimal GetTotalIncome()
        {
            return 0m + this._bookings
                .Where(b => b.BookingType == BookingType.Income)
                .Sum(b => b.GetAmount());
        }

        public IEnumerable<Booking> GetBookingsByCategory(Category category)
        {
            return [.. this._bookings.Where(b => b.Category.Id == category.Id)];
        }

        public IEnumerable<Booking> GetBookingsInDateRange(DateTime startDate, DateTime endDate)
        {
            return [.. this._bookings.Where(b => b.BookingDate >= startDate && b.BookingDate <= endDate)];
        }

        private bool IsBookingAssigned(Booking booking)
        {
            return booking != null && booking.Account != null && booking.Account.Id == this.Id;
        }

        private bool CheckIsEnoughBalance(Booking booking)
        {
            if (booking.BookingType == BookingType.Expense)
            {
                var balance = this.GetBalance(true);
                return balance + booking.GetAmount() >= 0m;
            }
            return true;
        }
    }
}