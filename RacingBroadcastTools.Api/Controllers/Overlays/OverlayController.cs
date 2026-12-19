using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Common.Mapping;
using RacingBroadcastTools.Application.Common.Persistence;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Domain.Overlays;

namespace RacingBroadcastTools.Api.Controllers.Overlays
{
    [Route("api/overlay")]
    [ApiController]
    public class OverlayController : GenericController<Overlay, OverlayDto>
    {
        public OverlayController(IRepository<Overlay> repository, IDtoFactory<Overlay, OverlayDto> dtoFactory)
            : base(repository, dtoFactory)
        {
        }

        [HttpGet("get-all")]
        public async Task<IEnumerable<OverlayDto>> GetAll()
        {
            return await this.repository.GetAllAsync(DtoFactory.ToDtoExpression());
        }
    }
}
