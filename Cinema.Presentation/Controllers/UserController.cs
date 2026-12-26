using Cinema.Shared.Dtos.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;

namespace Cinema.Presentation.Controllers
{
    public class UserController(IUserServices _userServices,
        IValidator<LoginRequest> _validatorLogin,
        IValidator<RegisterRequest> _validatorRegister,
        IValidator<RefreshTokenRequest> _validatorRefreshToken,
        IValidator<ForgetPasswordRequest> _validatorForgetPassword,
        IValidator<ResetPasswordRequest> _validatorResetPassword,
        IValidator<VerfiedAccountRequest> _validatorVerifyAccount,
        IValidator<ResendOtpRequest> _validatorResendOtp,
        IValidator<UpdateProfileRequest> _validatorUpdateProfile) : ApiController
    {
        [EnableRateLimiting("LoginPolicy")]
        [HttpPost("Login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorLogin, request);
            var result = await _userServices.Login(request, cancellationToken);
            return Ok(result);
        }

        [HttpPost("Logout")]
        public async Task<ActionResult<ApiResponse<bool>>> Logout(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorRefreshToken, request);
            var result = await _userServices.Logout(request, cancellationToken);
            return Ok(result);
        }

        [EnableRateLimiting("OtpPolicy")]
        [HttpPost("Register")]
        public async Task<ActionResult<ApiResponse<bool>>> Register(RegisterRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorRegister, request);
            var result = await _userServices.Register(request, cancellationToken);
            return Ok(result);
        }

        [EnableRateLimiting("OtpPolicy")]
        [HttpPost("ForgetPassword")]
        public async Task<ActionResult<ApiResponse<bool>>> ForgetPassword(ForgetPasswordRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorForgetPassword, request);
            var result = await _userServices.ForgetPassword(request, cancellationToken);
            return Ok(result);
        }

        [HttpPost("ResetPassword")]
        public async Task<ActionResult<ApiResponse<bool>>> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorResetPassword, request);
            var result = await _userServices.ResetPassword(request, cancellationToken);
            return Ok(result);
        }

        [HttpPost("VerifyAccount")]
        public async Task<ActionResult<ApiResponse<bool>>> VerifyAccount(VerfiedAccountRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorVerifyAccount, request);
            var result = await _userServices.VerfiedAccount(request, cancellationToken);
            return Ok(result);
        }

        [EnableRateLimiting("OtpPolicy")]
        [HttpPost("ResendOtp")]
        public async Task<ActionResult<ApiResponse<bool>>> ResendOtp(ResendOtpRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorResendOtp, request);
            var result = await _userServices.ResendOtp(request, cancellationToken);
            return Ok(result);
        }

        [HttpPost("RefreshToken")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken(RefreshTokenRequest refreshToken, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorRefreshToken, refreshToken);
            return Ok(await _userServices.LoginWithRefreshToken(refreshToken, cancellationToken));
        }

        [Authorize]
        [HttpPost("ProfileImage")]
        public async Task<ActionResult<ApiResponse<string>>> UploadProfileImage(IFormFile file, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _userServices.UploadProfileImage(userId, file, cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("ProfileImage")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteProfileImage(CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _userServices.DeleteProfileImage(userId, cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("Profile")]
        public async Task<ActionResult<ApiResponse<ProfileResponse>>> GetProfile(CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _userServices.GetProfile(userId, cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("Profile")]
        public async Task<ActionResult<ApiResponse<ProfileResponse>>> UpdateProfile(UpdateProfileRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorUpdateProfile, request);
            var userId = GetCurrentUserId();
            var result = await _userServices.UpdateProfile(userId, request, cancellationToken);
            return Ok(result);
        }
    }
}