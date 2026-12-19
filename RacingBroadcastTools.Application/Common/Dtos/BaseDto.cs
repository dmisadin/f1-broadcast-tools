using RacingBroadcastTools.Application.Common.Grid;

namespace RacingBroadcastTools.Application.Common.Dtos
{
    public class BaseDto
    {
        [GridColumn("Id", IsUnique = true)]
        public int Id { get; set; } = 0;
    }
}
