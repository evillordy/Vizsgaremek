using System.ComponentModel.DataAnnotations;

namespace GameDiaryBackend.Models.DTO
{
    public class NewReviewDto
    {
        public string Review1 { get; set; } = null!;
        public string UserName { get; set; } = null!;

        public string GameName { get; set; } = null!;

        [Range(1,10, ErrorMessage = "Csak 1 és 10 között lehet pontozni!")]
        public sbyte Rating { get; set; }
      
     
    }
}
