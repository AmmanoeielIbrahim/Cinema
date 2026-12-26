using Cinema.Shared.Dtos.Hall;

namespace Cinema.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HallController(IHallServices _hallServices,
    IValidator<CreateHallRequest> _validatorCreateHall,
    IValidator<UpdateHallRequest> _validatorUpdateHall) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<HallResponse>>> CreateHall(CreateHallRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorCreateHall, request);
            var result = await _hallServices.CreateHall(request, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{hallId}")]
        public async Task<ActionResult<ApiResponse<HallResponse>>> GetHall(Guid hallId, CancellationToken cancellationToken)
        {
            var result = await _hallServices.GetHall(hallId, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<HallResponse>>>> GetAllHalls(int? pageIndex, CancellationToken cancellationToken)
        {
            var result = await _hallServices.GetAllHalls(pageIndex, cancellationToken);
            return Ok(result);
        }

        [HttpPut("{hallId}")]
        public async Task<ActionResult<ApiResponse<HallResponse>>> UpdateHall(Guid hallId, UpdateHallRequest request, CancellationToken cancellationToken)
        {
            CheckValidator(_validatorUpdateHall, request);
            var result = await _hallServices.UpdateHall(hallId, request, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{hallId}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteHall(Guid hallId, CancellationToken cancellationToken)
        {
            var result = await _hallServices.DeleteHall(hallId, cancellationToken);
            return Ok(result);
        }
    }
}