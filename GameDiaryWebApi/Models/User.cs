using System;
using System.Collections.Generic;

namespace GameDiaryWebApi.Models;

public partial class User
{
    public string Id { get; set; } = null!;

    public string? UserName { get; set; }

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public bool Role { get; set; }
}
