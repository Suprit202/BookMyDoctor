using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("SpecializationLookup")]
public partial class SpecializationLookup
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [InverseProperty("Specialization")]
    public virtual ICollection<UserDesignation> UserDesignations { get; set; } = new List<UserDesignation>();
}
