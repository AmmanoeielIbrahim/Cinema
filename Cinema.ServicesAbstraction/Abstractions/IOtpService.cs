namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IOtpService
    {
        Task<string> CreateOtp(Guid userId, string email, CancellationToken cancellationToken = default);

        Task SendOtp(Guid userId, string email, bool isResetPassword = false);

        Task<bool> VerifyOtp(Guid userId, string otp, bool confirmEmail = false, CancellationToken cancellationToken = default);
    }
}