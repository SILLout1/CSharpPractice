using System;
using System.Collections.Generic;

namespace CSharpPractice.DataAccess.Task1.Models;

public partial class Movie
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public decimal TicketPrice { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
