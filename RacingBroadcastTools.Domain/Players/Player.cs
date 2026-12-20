using RacingBroadcastTools.Domain.Common;
using RacingBroadcastTools.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RacingBroadcastTools.Domain.Players
{
    public class Player : BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public Nationality? Nationality { get; set; }
    }
}
