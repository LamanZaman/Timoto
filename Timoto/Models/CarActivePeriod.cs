using Timoto.Areas.Admin.Models.Base;

namespace Timoto.Models
{
    public class CarActivePeriod : BaseEntity

    {
        public int CarId { get; set; }
        public Car Car { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
