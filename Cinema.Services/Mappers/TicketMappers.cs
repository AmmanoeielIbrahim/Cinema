using Cinema.Shared.Dtos.Booking;
using Riok.Mapperly.Abstractions;

namespace Cinema.Services.Mappers
{
    [Mapper]
    public partial class TicketMappers
    {
        public partial TicketResponse ToDto(Ticket ticket);

        public partial IEnumerable<TicketResponse> ToDtos(IEnumerable<Ticket> tickets);
    }
}