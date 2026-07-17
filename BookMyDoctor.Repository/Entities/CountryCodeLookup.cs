using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

[Table("CountryCodeLookup")]
public partial class CountryCodeLookup
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string CountryName { get; set; } = null!;

    [Column("ISOCode")]
    [StringLength(2)]
    [Unicode(false)]
    public string Isocode { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string DialCode { get; set; } = null!;

    [InverseProperty("CountryCodeNavigation")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
