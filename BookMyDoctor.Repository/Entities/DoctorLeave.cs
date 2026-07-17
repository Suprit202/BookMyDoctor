using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("DoctorLeave")]
[Index("DoctorId", "LeaveDate", Name = "UQ_Doctor_Leave", IsUnique = true)]
public partial class DoctorLeave
{
    [Key]
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public DateOnly LeaveDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    [ForeignKey("DoctorId")]
    [InverseProperty("DoctorLeaves")]
    public virtual Doctor Doctor { get; set; } = null!;
}
