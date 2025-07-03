using Timoto.Models;

namespace Timoto.ViewModels
{
    public class DetailVM
    {
        public Car Cars { get; set; }
        public BookingVM BookingVM { get; set; } = new BookingVM();

        public List<CarActivePeriod> ActivePeriods { get; set; } = new();
        public List<BookingVM> Bookings { get; set; } = new List<BookingVM>();
        public CarWeeklyAvailability WeeklyAvailability { get; set; }
    }
}
