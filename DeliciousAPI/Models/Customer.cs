using System.ComponentModel.DataAnnotations.Schema;

namespace DeliciousApi.Models;

public partial class Customer
{
    public int Id { get; set; }
    [Column(TypeName = "nvarchar(100)")]
    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Address { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

}