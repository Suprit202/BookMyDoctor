using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookMyDoctor.Repository.Entities;

public partial class File
{
    [Key]
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int EntityType { get; set; }

    public int EntityId { get; set; }

    public int FileType { get; set; }

    [StringLength(255)]
    public string FileName { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int UpdatedBy { get; set; }

    [ForeignKey("EntityType")]
    [InverseProperty("Files")]
    public virtual EntityLookup EntityTypeNavigation { get; set; } = null!;

    [ForeignKey("FileType")]
    [InverseProperty("Files")]
    public virtual FileLookup FileTypeNavigation { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Files")]
    public virtual User? User { get; set; }
}
