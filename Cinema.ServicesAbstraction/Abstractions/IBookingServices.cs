using Cinema.Shared.Dtos.Booking;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IBookingServices
    {
        Task<ApiResponse<BookingResponse>> CreateBookingAsync(Guid userId, BookingRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<BookingResponse>> GetBookingAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default);

        Task<ApiResponse<IEnumerable<BookingResponse>>> GetMyBookingsAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> ConfirmBooking(Guid bookingId, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeleteBookingAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default);

        Task<ApiResponse<BookingResponse>> UpdateBookingAsync(Guid userId, Guid bookingId, UpdateBookingRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> CancelBookingAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default);

        Task<ApiResponse<RefundResponse>> RefundAsync(RefundRequest request, CancellationToken cancellationToken = default);

        Task SendRefundQrEmailAsync(Guid bookingId, decimal refundAmount, int deductionPercent);

        Task DeleteCancelledBookingTicketsAsync(Guid bookingId);
    }
}