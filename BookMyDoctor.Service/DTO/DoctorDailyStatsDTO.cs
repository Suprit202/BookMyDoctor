namespace BookMyDoctor.Service.DTO
{
    public class DoctorDailyStatsDTO
    {
        public int TotalToday { get; set; }
        public int CompletedToday { get; set; }
        public int PendingToday { get; set; }
    }
}