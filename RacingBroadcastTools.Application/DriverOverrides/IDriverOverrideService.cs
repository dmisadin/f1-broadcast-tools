using RacingBroadcastTools.Application.DriverOverrides.Dtos;
using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.DriverOverrides;

public interface IDriverOverrideService
{
    List<DriverOverrideDto> GetAll();
    DriverBasicDetails? GetDriverBasicDetails(int vehicleIdx);
    Task UpdateOverrides(List<DriverOverrideDto> drivers, CancellationToken ct);
}
