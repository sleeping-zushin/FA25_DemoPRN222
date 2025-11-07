using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public partial class PantherType
{
    public int PantherTypeId { get; set; }

    public string PantherTypeName { get; set; } = null!;

    public string? Origin { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<PantherProfile> PantherProfiles { get; set; } = new List<PantherProfile>();
}
