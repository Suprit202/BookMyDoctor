using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("EntityLookup")]
public partial class EntityLookup
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [InverseProperty("EntityTypeNavigation")]
    public virtual ICollection<File> Files { get; set; } = new List<File>();
}
