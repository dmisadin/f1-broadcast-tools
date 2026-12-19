using RacingBroadcastTools.Application.Common.Dtos;
using RacingBroadcastTools.Application.Common.Grid;
using RacingBroadcastTools.Domain.Enums;

namespace RacingBroadcastTools.Application.Players.Dtos
{
    public class PlayerDto : BaseDto
    {
        [GridColumn("Name")]
        public string Name { get; set; }

        [GridColumn("Nationality", Type="string")]
        public Nationality? Nationality { get; set; }
    }
}
