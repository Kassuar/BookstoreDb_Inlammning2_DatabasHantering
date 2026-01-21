using System;
using System.Collections.Generic;

namespace BookstoreDb.Models;

public partial class Author
{
    public int Id { get; set; }

    public string? FörNamn { get; set; }

    public string? EfterNamn { get; set; }

    public DateTime? FödelseDatum { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
