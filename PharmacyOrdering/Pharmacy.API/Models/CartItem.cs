using System;
using System.Collections.Generic;

namespace Pharmacy.API.Models;

public partial class CartItem
{
    public int CartItemId { get; set; }

    public int UserId { get; set; }

    public int MedicineId { get; set; }

    public int Quantity { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Medicine Medicine { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
