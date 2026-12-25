using System;
using System.Collections.Generic;

namespace GameDiaryWebApi.Models;

public partial class Userrole
{
    public string UserId { get; set; } = null!;

    public string Roled { get; set; } = null!;

    public virtual Role RoledNavigation { get; set; } = null!;
}
