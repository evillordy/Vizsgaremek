namespace GameDiaryWebApi.Models
{
    public class Games
    {
        public Int32 Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Developer { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Reviews { get; set; }
    }
}
