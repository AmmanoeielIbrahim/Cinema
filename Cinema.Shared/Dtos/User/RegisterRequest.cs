namespace Cinema.Shared.Dtos.User
{
    public sealed record RegisterRequest(
       string Email,
       string FirstName,
       string LastName,
       string PhoneNumber,
       string Password,
       string PasswordConfirm,
       DateOnly BirthDate);
}