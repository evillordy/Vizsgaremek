using System;
using System.Collections.Generic;

namespace GameDiaryBackend.Models;

public partial class Review
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public int GameId { get; set; }

    public string Review1 { get; set; } = null!;

    public sbyte Rating { get; set; }

    public DateTime? PostTime { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
