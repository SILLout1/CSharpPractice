using System;
using System.Collections.Generic;

namespace CSharpPractice.DataAccess.Task1.Models;

public partial class Booking
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int MovieId { get; set; }

    public int SeatsCount { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsPaid { get; set; }

    public Guid BookingGuid { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Movie Movie { get; set; } = null!;
}
