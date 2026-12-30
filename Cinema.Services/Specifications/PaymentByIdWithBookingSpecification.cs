namespace Cinema.Services.Specifications
{
    internal class PaymentByIdWithBookingSpecification : BaseSpecification<Payment>
    {
        public PaymentByIdWithBookingSpecification(Guid paymentId)
            : base(p => p.Id == paymentId)
        {
            AddIncluding(p => p.Booking);
        }
    }
}
