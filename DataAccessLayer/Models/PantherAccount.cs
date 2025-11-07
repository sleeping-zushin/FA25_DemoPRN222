using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public partial class PantherAccount
{
    public int AccountId { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public int RoleId { get; set; }

    public virtual ICollection<PantherProfile> PantherProfiles { get; set; } = new List<PantherProfile>();
}
