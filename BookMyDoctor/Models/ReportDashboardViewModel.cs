using BookMyDoctor.Service.DTOs;

namespace BookMyDoctor.Models
{
    public class ReportDashboardViewModel
    {
        public int SelectedMonth { get; set; }
        public int SelectedYear { get; set; }
        public int CurrentYear { get; set; }
        public string[] Months { get; set; } = null!;
        public IEnumerable<AppointmentSummaryReportDTO> SummaryReport { get; set; } = new List<AppointmentSummaryReportDTO>();
        public IEnumerable<AppointmentDetailedReportDTO> DetailedReport { get; set; } = new List<AppointmentDetailedReportDTO>();
    }
}