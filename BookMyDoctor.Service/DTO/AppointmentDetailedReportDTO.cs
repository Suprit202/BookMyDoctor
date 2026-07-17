namespace BookMyDoctor.Service.DTOs
{
    public class AppointmentDetailedReportDTO
    {
        public DateOnly Date { get; set; }
        public string PatientName { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}