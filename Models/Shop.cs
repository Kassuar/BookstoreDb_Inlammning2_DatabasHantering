using System;
using System.Collections.Generic;

namespace BookstoreDb.Models;

public partial class Shop
{
    public int ShopId { get; set; }

    public string? ShopName { get; set; }

    public string? ShopAdress { get; set; }

    public string? ShopTelephoneNumber { get; set; }

    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
