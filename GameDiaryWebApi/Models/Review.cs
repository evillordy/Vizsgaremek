using System;
using System.Collections.Generic;

namespace GameDiaryWebApi.Models;

public partial class Review
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public string GameId { get; set; } = null!;

    public string Review1 { get; set; } = null!;

    public ulong Rating { get; set; }

    public DateTime? PostTime { get; set; }
}
