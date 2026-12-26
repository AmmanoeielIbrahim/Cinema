using Cinema.Shared.Dtos.User;
using Microsoft.AspNetCore.Http;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IUserServices
    {
        Task<ApiResponse<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> Logout(RefreshTokenRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> Register(RegisterRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> ForgetPassword(ForgetPasswordRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> VerfiedAccount(VerfiedAccountRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> ResendOtp(ResendOtpRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<LoginResponse>> LoginWithRefreshToken(RefreshTokenRequest request, CancellationToken cancellationToken = default);

        Task<ApiResponse<string>> UploadProfileImage(Guid userId, IFormFile file, CancellationToken cancellationToken = default);

        Task<ApiResponse<bool>> DeleteProfileImage(Guid userId, CancellationToken cancellationToken = default);

        Task<ApiResponse<ProfileResponse>> GetProfile(Guid userId, CancellationToken cancellationToken = default);

        Task<ApiResponse<ProfileResponse>> UpdateProfile(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
    }
}