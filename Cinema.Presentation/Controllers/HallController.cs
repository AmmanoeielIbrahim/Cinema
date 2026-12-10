using Cinema.Shared.Dtos.Hall;

namespace Cinema.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HallController(IHallServices _hallServices,
    IValidator<CreateHallRequest> _validatorCreateHall,
    IValidator<UpdateHallRequest> _validatorUpdateHall) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<HallResponse>>> CreateHall(CreateHallRequest request)
        {
            CheckValidator(_validatorCreateHall, request);
            var result = await _hallServices.CreateHall(request);
            return Ok(result);
        }

        [HttpGet("{hallId}")]
        public async Task<ActionResult<ApiResponse<HallResponse>>> GetHall(Guid hallId)
        {
            var result = await _hallServices.GetHall(hallId);
            return Ok(result);
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<HallResponse>>>> GetAllHalls(int? pageIndex)
        {
            var result = await _hallServices.GetAllHalls(pageIndex);
            return Ok(result);
        }

        [HttpPut("{hallId}")]
        public async Task<ActionResult<ApiResponse<HallResponse>>> UpdateHall(Guid hallId, UpdateHallRequest request)
        {
            CheckValidator(_validatorUpdateHall, request);
            var result = await _hallServices.UpdateHall(hallId, request);
            return Ok(result);
        }

        [HttpDelete("{hallId}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteHall(Guid hallId)
        {
            var result = await _hallServices.DeleteHall(hallId);
            return Ok(result);
        }
    }
}