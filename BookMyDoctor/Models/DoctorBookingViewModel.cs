using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Service.DTO;

namespace BookMyDoctor.Models
{
    public class DoctorBookingViewModel
    {
        public Doctor Doctor { get; set; } = null!;
        public DateTime SelectedDate { get; set; }
        public List<SlotAvailabilityViewModel> AvailableSlots { get; set; } = new List<SlotAvailabilityViewModel>();
        public bool IsOnLeave { get; set; }
    }
}
