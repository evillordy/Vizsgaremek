namespace GameDiaryWebApi.Models.DTO
{
    public record GameStatDto
        (
          int GameId,
          double AverageRating,
          int TotalReviews,
          IReadOnlyDictionary<int, int> RatingDistribution
        );
        
   
}
