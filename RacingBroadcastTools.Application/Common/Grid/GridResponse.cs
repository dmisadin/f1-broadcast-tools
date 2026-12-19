using RacingBroadcastTools.Application.Common.Dtos;

namespace RacingBroadcastTools.Application.Common.Grid
{
    public class GridResponse<TDto> 
        where TDto : BaseDto
    {
        public IList<TDto> Records { get; set; } = new List<TDto>();
        public int TotalRecords { get; set; }
    }
}
