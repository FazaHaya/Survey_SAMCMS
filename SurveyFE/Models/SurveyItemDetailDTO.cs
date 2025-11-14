namespace SurveyFE.Models
{
    public class SurveyItemDetailDTO
    {
        public int ItemDetailId { get; set; }
        public int SurveyItemId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}