using System;
using System.Collections.Generic;

namespace GameDiaryWebApi.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public bool Role { get; set; }
    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
}
