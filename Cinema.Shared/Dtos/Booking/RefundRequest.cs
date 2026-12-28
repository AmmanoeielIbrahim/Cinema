using System.ComponentModel.DataAnnotations;

namespace Cinema.Shared.Dtos.Booking
{
    public sealed record RefundRequest
    {
        [Required, MaxLength(128)]
        public string RefundCode { get; init; } = string.Empty;
    }
}