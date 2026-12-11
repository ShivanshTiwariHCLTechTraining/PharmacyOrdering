using System;
using System.Collections.Generic;

namespace Pharmacy.API.Models;

public partial class InventoryLog
{
    public int LogId { get; set; }

    public int MedicineId { get; set; }

    public int? OrderId { get; set; }

    public int ChangeQty { get; set; }

    public string Reason { get; set; } = null!;

    public DateTime LoggedAt { get; set; }

    public virtual Medicine Medicine { get; set; } = null!;

    public virtual Order? Order { get; set; }
}
