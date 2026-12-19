using System.ComponentModel.DataAnnotations;

namespace RacingBroadcastTools.Domain.Common
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
