using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GameDiaryBackend.Models;

public partial class Role
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;
        
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
