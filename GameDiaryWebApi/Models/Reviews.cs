namespace GameDiaryWebApi.Models
{
    public class Reviews
    {
        public Int32 Id { get; set; }
        public Int32 UserID { get; set; }
        public string GameID { get; set; }
        public string Review {  get; set; }
        public string Rating { get; set; }
        public DateTime PostTime { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}
