using System;
using System.Collections.Generic;

namespace BookstoreDb.Models;

public partial class Stock
{
    public int ShopId { get; set; }

    public long Isbn { get; set; }

    public int Quantity { get; set; }

    public virtual Book IsbnNavigation { get; set; } = null!;

    public virtual Shop Shop { get; set; } = null!;
}
