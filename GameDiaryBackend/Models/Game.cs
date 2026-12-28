using System;
using System.Collections.Generic;

namespace GameDiaryBackend.Models;

public partial class Game
{
    public int Id { get; set; }

    public string GameName { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public string Developer { get; set; } = null!;

    public DateTime? ReleaseDate { get; set; }

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
