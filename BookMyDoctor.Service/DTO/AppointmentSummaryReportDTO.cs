namespace BookMyDoctor.Service.DTOs
{
    public class AppointmentSummaryReportDTO
    {
        public DateOnly Date { get; set; }
        public int TotalAppointments { get; set; }
        public int ClosedCount { get; set; }
        public int CancelledCount { get; set; }
    }
}