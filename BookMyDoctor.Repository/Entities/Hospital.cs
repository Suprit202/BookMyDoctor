using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("Hospital")]
[Index("RegistrationNumber", Name = "UK_Hospital_RegistrationNumber", IsUnique = true)]
public partial class Hospital
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string RegistrationNumber { get; set; } = null!;

    public int CountryId { get; set; }

    public int StateId { get; set; }

    [StringLength(250)]
    public string Location { get; set; } = null!;

    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    [InverseProperty("Hospital")]
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    [ForeignKey("CountryId")]
    [InverseProperty("Hospitals")]
    public virtual CountryLookup Country { get; set; } = null!;

    [ForeignKey("StateId")]
    [InverseProperty("Hospitals")]
    public virtual StateLookup State { get; set; } = null!;

    [InverseProperty("Hospital")]
    public virtual ICollection<UserHospitalMapping> UserHospitalMappings { get; set; } = new List<UserHospitalMapping>();
}
