using System;
using System.Collections.Generic;

namespace Pharmacy.API.Models;

public partial class Prescription
{
    public int PrescriptionId { get; set; }

    public int UserId { get; set; }

    public string FileUrl { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int? ReviewedBy { get; set; }

    public string? ReviewNotes { get; set; }

    public DateTime UploadedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User? ReviewedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
