using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Services.Specifications
{
    internal class PaymentByTransactionRefSpecification : BaseSpecification<Payment>
    {
        public PaymentByTransactionRefSpecification(string transactionRef)
            : base(p => p.TransactionRef == transactionRef)
        {
            AddIncluding(p => p.Booking);
        }
    }
}