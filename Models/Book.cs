using System;
using System.Collections.Generic;

namespace BookstoreDb.Models;

public partial class Book
{
    public long Isbn { get; set; }

    public string? Title { get; set; }

    public string? WrittenLanguage { get; set; }

    public decimal? Price { get; set; }

    public DateOnly? DateofRelease { get; set; }

    public int? AuthorId { get; set; }

    public virtual Author? Author { get; set; }

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
