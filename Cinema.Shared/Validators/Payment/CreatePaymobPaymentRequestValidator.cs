using Cinema.Shared.Dtos.Payment;
using Cinema.Shared.Enums;
using FluentValidation;

namespace Cinema.Shared.Validators.Payment
{
    public class CreatePaymobPaymentRequestValidator : AbstractValidator<CreatePaymobPaymentRequest>
    {
        public CreatePaymobPaymentRequestValidator()
        {
            RuleFor(e => e.BookingId)
                .NotEmpty().WithMessage("Booking ID is required.");

            RuleFor(e => e.Method)
                .Must(m => m is PaymentMethod.Card or PaymentMethod.Wallet)
                .WithMessage("Paymob supports only Card or Wallet payment methods.");
        }
    }
}