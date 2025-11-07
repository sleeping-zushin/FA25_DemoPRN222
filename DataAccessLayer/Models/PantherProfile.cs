using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public partial class PantherProfile
{
    public int PantherProfileId { get; set; }

    public string Name { get; set; } = null!;

    public decimal? Weight { get; set; }

    public string? Characteristics { get; set; }

    public string? Warning { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public int PantherTypeId { get; set; }

    public int AccountId { get; set; }

    public virtual PantherAccount Account { get; set; } = null!;

    public virtual PantherType PantherType { get; set; } = null!;
}
