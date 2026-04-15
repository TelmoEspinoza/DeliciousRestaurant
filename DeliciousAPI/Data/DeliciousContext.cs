using System.Security.Authentication;
using DeliciousApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliciousApi.Data;

public partial class DeliciousContext : DbContext
{
    public DeliciousContext() { }

    public DeliciousContext(DbContextOptions<DeliciousContext> options) : base(options) { }

    public virtual DbSet<Customer> Customers { get; set; }
    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceDetail> InvoiceDetails { get; set; }

    public virtual DbSet<Product> Products { get; set; }

}
