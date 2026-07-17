using BookMyDoctor.Service.DTO;
using System.Collections.Generic;

namespace BookMyDoctor.Models
{
    public class PatientDashboardViewModel
    {
        public string? SearchQuery { get; set; }
        public bool HasSearched { get; set; }

        public List<DashboardAppointmentDTO> UpcomingAppointments { get; set; } = new List<DashboardAppointmentDTO>();
        public List<DashboardAppointmentDTO> PastAppointments { get; set; } = new List<DashboardAppointmentDTO>();

        public bool HasAnyAppointments => UpcomingAppointments.Count > 0 || PastAppointments.Count > 0;
    }
}