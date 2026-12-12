namespace Cinema.Shared.Dtos.Seat
{
    public record MapSeatsResponse
    {
        public bool IsAvailable { get; init; } = true;
        public SeatResponse Seat { get; init; } = default!;
    }
}