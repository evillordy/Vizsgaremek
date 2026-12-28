namespace GameDiaryBackend.Models.DTO
{
    public class GameListDto
    {
        public Guid Id { get; set; }

        public string GameName { get; set; } = null!;

        public string Genre { get; set; } = null!;

        public string Developer { get; set; } = null!;

        public DateTime? ReleaseDate { get; set; }
    }
}
