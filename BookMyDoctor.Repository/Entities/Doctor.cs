using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("Doctor")]
[Index("UserId", Name = "UQ__Doctor__1788CC4D931A09AD", IsUnique = true)]
public partial class Doctor
{
    [Key]
    public int Id { get; set; }

    [StringLength(150)]
    public string DoctorName { get; set; } = null!;

    public int UserId { get; set; }

    public int AppointmentSlotTime { get; set; }

    public TimeOnly DayStartTime { get; set; }

    public TimeOnly DayEndTime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Doctor")]
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    [InverseProperty("Doctor")]
    public virtual ICollection<DoctorLeave> DoctorLeaves { get; set; } = new List<DoctorLeave>();

    [ForeignKey("UserId")]
    [InverseProperty("Doctor")]
    public virtual User User { get; set; } = null!;
}
