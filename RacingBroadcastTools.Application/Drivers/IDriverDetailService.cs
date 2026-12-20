using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Drivers.Models;

namespace RacingBroadcastTools.Application.Drivers;

public interface IDriverDetailService
{
    IEnumerable<DriverBasicDetails> GetDriverBasicDetails();
    List<LookupDto> GetDriverLookupDto(IEnumerable<int> vehicleIdxs);
    string GetDriverName(int vehicleIdx);
}
