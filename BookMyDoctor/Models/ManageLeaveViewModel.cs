using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BookMyDoctor.Service.DTO; 

namespace BookMyDoctor.Models
{
    public class ManageLeaveViewModel
    {
        [Required(ErrorMessage = "Please select a date for your leave.")]
        public DateOnly NewLeaveDate { get; set; }

        public IEnumerable<DoctorLeaveDTO> UpcomingLeaves { get; set; } = new List<DoctorLeaveDTO>();
    }
}