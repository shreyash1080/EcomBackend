using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.data;

[Table("Address")]
public partial class Address
{
    [Key]
    public long AddressId { get; set; }

    public long OrderId { get; set; }

    public long UserId { get; set; }

    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [StringLength(255)]
    public string Email { get; set; } = null!;

    [StringLength(20)]
    public string Phone { get; set; } = null!;

    [StringLength(255)]
    public string AddressLine1 { get; set; } = null!;

    [StringLength(255)]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string City { get; set; } = null!;

    [StringLength(100)]
    public string State { get; set; } = null!;

    [StringLength(20)]
    public string PostalCode { get; set; } = null!;

    [StringLength(100)]
    public string? Country { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Addresses")]
    public virtual User User { get; set; } = null!;

    [InverseProperty("Address")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
