namespace BookMyDoctor.Models
{
    public class SlotAvailabilityViewModel
    {
        public string Time { get; set; } = null!;
        public bool IsBooked { get; set; }
        public bool IsPast { get; set; }
    }
}
