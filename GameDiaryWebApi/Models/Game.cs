using System;
using System.Collections.Generic;

namespace GameDiaryWebApi.Models;

public partial class Game
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public string Developer { get; set; } = null!;

    public DateTime? ReleaseDate { get; set; }
}
