using Cinema.Shared.Dtos.Payment;
using Cinema.Shared.Enums;
using FluentValidation;

namespace Cinema.Shared.Validators.Payment
{
    public class CashierWalkInRequestValidator : AbstractValidator<CashierWalkInRequest>
    {
        public CashierWalkInRequestValidator()
        {
            RuleFor(e => e.ShowtimeId)
                .NotEmpty().WithMessage("Showtime ID is required.");

            RuleFor(e => e.SeatIds)
                .NotNull().WithMessage("Seat IDs are required.")
                .NotEmpty().WithMessage("At least one seat must be selected.")
                .Must(ids => ids.All(id => id != Guid.Empty))
                .WithMessage("Seat IDs cannot contain empty values.")
                .Must(ids => ids.Distinct().Count() == ids.Count)
                .WithMessage("Duplicate seat IDs are not allowed.");

            RuleFor(e => e.Method)
                .Must(m => m is PaymentMethod.Cash or PaymentMethod.Card)
                .WithMessage("Cashier supports only Cash or Card payment methods.");

            RuleFor(e => e.CustomerEmail)
                .EmailAddress()
                .When(e => !string.IsNullOrWhiteSpace(e.CustomerEmail))
                .WithMessage("Customer email is invalid.");
        }
    }
}