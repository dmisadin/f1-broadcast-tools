using Microsoft.AspNetCore.Mvc;
using RacingBroadcastTools.Application.DriverOverrides;
using RacingBroadcastTools.Application.DriverOverrides.Dtos;

namespace RacingBroadcastTools.Api.Controllers.DriverOverrides
{
    [Route("api/driver-override")]
    [ApiController]
    public class DriverOverrideController : ControllerBase
    {
        private readonly IDriverOverrideService driverOverrideService;

        public DriverOverrideController(IDriverOverrideService driverOverrideService)
        {
            this.driverOverrideService = driverOverrideService;   
        }

        [HttpGet("get-all")]
        public List<DriverOverrideDto> GetAll()
        {
            return this.driverOverrideService.GetAll();
        }

        [HttpPost("update")]
        public async Task Update([FromBody] List<DriverOverrideDto> driverOverrides, CancellationToken ct)
        {
            await this.driverOverrideService.UpdateOverrides(driverOverrides, ct);
        }
    }
}
