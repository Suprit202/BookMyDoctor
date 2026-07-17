using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("Appointment")]
[Index("AppointmentCode", Name = "UQ_Appointment_AppointmentCode")]
[Index("DoctorId", "AppointmentDate", "AppointmentTime", Name = "UQ_Doctor_TimeSlot", IsUnique = true)]
public partial class Appointment
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string AppointmentCode { get; set; } = null!;

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly AppointmentTime { get; set; }

    public int DoctorId { get; set; }

    public int HospitalId { get; set; }

    [StringLength(150)]
    public string PatientEmail { get; set; } = null!;

    public int CountryCodeId { get; set; }

    [StringLength(20)]
    public string PatientPhoneNumber { get; set; } = null!;

    public int StatusId { get; set; }

    public string? Remarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    [StringLength(150)]
    public string PatientName { get; set; } = null!;

    [ForeignKey("DoctorId")]
    [InverseProperty("Appointments")]
    public virtual Doctor Doctor { get; set; } = null!;

    [ForeignKey("HospitalId")]
    [InverseProperty("Appointments")]
    public virtual Hospital Hospital { get; set; } = null!;

    [ForeignKey("StatusId")]
    [InverseProperty("Appointments")]
    public virtual StatusLookup Status { get; set; } = null!;

    [ForeignKey("CountryCodeId")]
    public virtual CountryCodeLookup CountryCode { get; set; } = null!;
}
