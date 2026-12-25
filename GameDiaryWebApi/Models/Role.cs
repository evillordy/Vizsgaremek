using System;
using System.Collections.Generic;

namespace GameDiaryWebApi.Models;

public partial class Role
{
    public string Id { get; set; } = null!;

    public string? UserName { get; set; }

    public virtual ICollection<Userrole> Userroles { get; set; } = new List<Userrole>();
}
