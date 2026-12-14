using Cinema.Shared.Dtos.Booking;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IBookingServices
    {
        Task<ApiResponse<BookingResponse>> CreateBookingAsync(Guid userId, BookingRequest request);

        Task<ApiResponse<BookingResponse>> GetBookingAsync(Guid userId, Guid bookingId);

        Task<ApiResponse<bool>> ConfirmBooking(Guid bookingId);

        Task<ApiResponse<bool>> DeleteBookingAsync(Guid userId, Guid bookingId);

        Task<ApiResponse<BookingResponse>> UpdateBookingAsync(Guid userId, Guid bookingId, BookingRequest request);
    }
}