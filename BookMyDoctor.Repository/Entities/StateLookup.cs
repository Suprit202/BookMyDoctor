using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("StateLookup")]
public partial class StateLookup
{
    [Key]
    public int Id { get; set; }

    [StringLength(30)]
    public string Name { get; set; } = null!;
    public int CountryId { get; set; }
    [ForeignKey("CountryId")]
    [InverseProperty("States")]
    public virtual CountryLookup Country { get; set; } = null!;

    [InverseProperty("State")]
    public virtual ICollection<Hospital> Hospitals { get; set; } = new List<Hospital>();
}
