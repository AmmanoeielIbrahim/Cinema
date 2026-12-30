using Cinema.Shared.Dtos.Payment;

namespace Cinema.Presentation.Controllers
{
    [Authorize]
    public class PaymentController(
        IPaymentServices _paymentServices,
        IValidator<CreatePaymobPaymentRequest> _paymobValidator,
        IValidator<CashierWalkInRequest> _walkInValidator) : ApiController
    {
        [HttpPost("paymob")]
        public async Task<ActionResult<ApiResponse<PaymentResponse>>> CreatePaymobPayment(
            CreatePaymobPaymentRequest request,
            CancellationToken cancellationToken)
        {
            CheckValidator(_paymobValidator, request);
            var userId = GetCurrentUserId();
            var result = await _paymentServices.CreatePaymobPaymentAsync(userId, request, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Cashier")]
        [HttpPost("cashier/walk-in")]
        public async Task<ActionResult<ApiResponse<PaymentResponse>>> CreateCashierWalkInPayment(
            CashierWalkInRequest request,
            CancellationToken cancellationToken)
        {
            CheckValidator(_walkInValidator, request);
            var cashierUserId = GetCurrentUserId();
            var result = await _paymentServices.CreateCashierWalkInPaymentAsync(cashierUserId, request, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<PaymentResponse>>> GetPayment(Guid id, CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _paymentServices.GetPaymentByIdAsync(userId, id, cancellationToken);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("paymob/webhook")]
        public async Task<ActionResult<ApiResponse<bool>>> PaymobWebhook([FromQuery] string hmac, CancellationToken cancellationToken)
        {
            using var reader = new StreamReader(Request.Body);
            var payload = await reader.ReadToEndAsync(cancellationToken);
            var result = await _paymentServices.HandlePaymobWebhookAsync(payload, hmac, cancellationToken);
            return Ok(result);
        }
    }
}