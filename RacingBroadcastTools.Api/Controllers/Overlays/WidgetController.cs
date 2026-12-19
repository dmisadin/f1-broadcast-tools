using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.Common.Mapping;
using RacingBroadcastTools.Application.Common.Persistence;
using RacingBroadcastTools.Application.Overlays.Dtos;
using RacingBroadcastTools.Domain.Overlays;

namespace RacingBroadcastTools.Api.Controllers.Overlays
{
    [Route("api/widget")]
    [ApiController]
    public class WidgetController : GenericController<Widget, WidgetDto>
    {
        public WidgetController(IRepository<Widget> repository, IDtoFactory<Widget, WidgetDto> dtoFactory)
            : base(repository, dtoFactory)
        {
        }
    }
}
