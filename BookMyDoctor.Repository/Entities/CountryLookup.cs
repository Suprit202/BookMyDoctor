using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("CountryLookup")]
public partial class CountryLookup
{
    [Key]
    public int Id { get; set; }

    [StringLength(30)]
    public string Name { get; set; } = null!;

    [InverseProperty("Country")]
    public virtual ICollection<Hospital> Hospitals { get; set; } = new List<Hospital>();
    [InverseProperty("Country")]
    public virtual ICollection<StateLookup> States { get; set; } = new List<StateLookup>();
}
