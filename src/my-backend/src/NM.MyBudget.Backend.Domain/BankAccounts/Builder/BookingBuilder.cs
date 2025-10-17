using System.Reflection.Emit;
using NM.MyBudget.Backend.Domain.BankAccounts.Enums;
using NM.MyBudget.Backend.Domain.BankAccounts.Models;
using NM.MyBudget.Backend.Domain.Kernel.Builder;

namespace NM.MyBudget.Backend.Domain.BankAccounts.Builder
{
    public class BookingBuilder : BusinessModelBuilder<Booking>
    {
        private uint? _amountInCents;
        private BookingType? _bookingType;
        private DateTime? _bookingDate;
        private Category? _category;
        private string? _description;
        private BankAccount? _account;
        private BankAccount? _counterpartyAccount;

        internal BookingBuilder(BankAccount account)
        {
            this._account = account ?? throw new ArgumentNullException(nameof(account));
        }

        public BookingBuilder WithAmountInCents(uint cents)
        {
            if (_amountInCents.HasValue && _amountInCents.Value != cents)
                throw new InvalidOperationException("Amount already set with a different value.");
            this._amountInCents = cents;
            return this;
        }

        public BookingBuilder WithAmount(decimal amount)
        {
            var isNegative = amount < 0m;
            var cents = ToPositiveCents(amount);

            if (_amountInCents.HasValue && _amountInCents.Value != cents)
                throw new InvalidOperationException("Amount already set with a different value.");

            this._amountInCents = cents;

            if (_bookingType.HasValue)
            {
                var expectedExpense = _bookingType.Value == BookingType.Expense;
                if (expectedExpense != isNegative)
                    throw new InvalidOperationException("Amount sign conflicts with already set booking type.");
            }
            else
            {
                _bookingType = isNegative ? BookingType.Expense : BookingType.Income;
            }

            return this;
        }

        public BookingBuilder AsExpense()
        {
            if (_bookingType.HasValue && _bookingType.Value != BookingType.Expense)
                throw new InvalidOperationException("Booking type already set to a different value.");
            _bookingType = BookingType.Expense;
            return this;
        }

        public BookingBuilder AsIncome()
        {
            if (_bookingType.HasValue && _bookingType.Value != BookingType.Income)
                throw new InvalidOperationException("Booking type already set to a different value.");
            _bookingType = BookingType.Income;
            return this;
        }

        public BookingBuilder WithBookingDate(DateTime date)
        {
            this._bookingDate = date;
            return this;
        }

        public BookingBuilder WithCategory(Category category)
        {
            this._category = category ?? throw new ArgumentNullException(nameof(category));
            return this;
        }
        public BookingBuilder WithDescription(string description)
        {
            this._description = description ?? throw new ArgumentNullException(nameof(description));
            return this;
        }
        public BookingBuilder WithCounterpartyAccount(BankAccount counterpartyAccount)
        {
            this._counterpartyAccount = counterpartyAccount ?? throw new ArgumentNullException(nameof(counterpartyAccount));
            return this;
        }

        public override Booking Build()
        {
            var booking = new Booking(
                bookingType: _bookingType ?? throw new InvalidOperationException("Booking type must be specified."),
                bookingDate: _bookingDate ?? throw new InvalidOperationException("Booking date must be specified."),
                amountInCents: _amountInCents ?? throw new InvalidOperationException("Amount must be specified."),
                category: _category ?? throw new InvalidOperationException("Category must be specified."),
                description: _description ?? string.Empty,
                account: _account ?? throw new InvalidOperationException("Account must be specified."),
                counterpartyAccount: _counterpartyAccount
            );

            this._account.AddBooking(booking);
            return booking;
        }

        private static uint ToPositiveCents(decimal amount)
        {
            var cents = decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);
            if (cents < 0m) cents = decimal.Negate(cents);
            if (cents > uint.MaxValue) throw new OverflowException("Amount too large.");
            return (uint)cents;
        }
    }
}