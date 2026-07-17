using BookMyDoctor.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class DoctorBookingDTO
    {
        public Doctor Doctor { get; set; } = null!;
        public DateTime SelectedDate { get; set; }
        public List<SlotAvailabilityDTO> AvailableSlots { get; set; } = new List<SlotAvailabilityDTO>();

        public bool IsOnLeave { get; set; }
    }
}
