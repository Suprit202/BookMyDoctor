using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("UserHospitalMapping")]
[Index("UserId", "HospitalId", Name = "UQ_UserHospital", IsUnique = true)]
public partial class UserHospitalMapping
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int HospitalId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    [ForeignKey("HospitalId")]
    [InverseProperty("UserHospitalMappings")]
    public virtual Hospital Hospital { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("UserHospitalMappings")]
    public virtual User User { get; set; } = null!;
}
