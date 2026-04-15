using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DeliciousApi.Models;

public partial class Invoice
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

[Precision(18, 2)]
    public decimal TotalAmount { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
}
