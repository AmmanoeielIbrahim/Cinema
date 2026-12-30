namespace Cinema.Shared.Dtos.Seat
{
    public sealed record MapSeatsResponse(bool IsAvailable, SeatResponse Seat);
}