using Timoto.Models.Base;

namespace Timoto.Models
{
    public class CarWeeklyAvailability : BaseEntity
    {
        public int CarId { get; set; }
        public Car Car { get; set; }

        public bool IsMondayActive { get; set; }
        public bool IsTuesdayActive { get; set; }
        public bool IsWednesdayActive { get; set; }
        public bool IsThursdayActive { get; set; }
        public bool IsFridayActive { get; set; }
        public bool IsSaturdayActive { get; set; }
        public bool IsSundayActive { get; set; }
    }
}
