using System;
using System.Collections.Generic;

namespace GameDiaryWebApi.Models;

public partial class Userrole
{
    public Guid UserId { get; set; }

    public string Roled { get; set; } = null!;

    public virtual Role RoledNavigation { get; set; } = null!;
    public virtual ICollection<User> Roles { get; set; } = new List<User>();
}
