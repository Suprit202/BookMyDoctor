using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("DepartmentLookup")]
public partial class DepartmentLookup
{
    [Key]
    public int Id { get; set; }

    [StringLength(30)]
    public string Name { get; set; } = null!;

    [InverseProperty("Department")]
    public virtual ICollection<UserDesignation> UserDesignations { get; set; } = new List<UserDesignation>();
}
