using Cinema.Shared.Dtos.Booking;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class TicketMappers
    {
        [MapProperty(nameof(Ticket.Seat.RowLabel), nameof(TicketResponse.RowLabel))]
        [MapProperty(nameof(Ticket.Seat.SeatNumber), nameof(TicketResponse.SeatNumber))]
        [MapProperty(nameof(Ticket.Seat.Type), nameof(TicketResponse.SeatType))]
        public partial TicketResponse ToDto(Ticket ticket);

        public partial IEnumerable<TicketResponse> ToDtos(IEnumerable<Ticket> tickets);
    }
}
