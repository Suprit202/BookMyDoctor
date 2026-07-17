using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class SlotAvailabilityDTO
    {
        public string Time { get; set; } = null!;
        public bool IsBooked { get; set; }
        public bool IsPast { get; set; }
    }
}
