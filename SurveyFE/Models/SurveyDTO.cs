using System;
using System.Text.Json.Serialization;

namespace SurveyFE.Models
{
    public class SurveyDTO
    {
        [JsonPropertyName("surveyId")]
        public string SurveyId { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("startDate")]
        public DateTime StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public DateTime EndDate { get; set; }

        [JsonPropertyName("surveyItems")]
        public List<object> SurveyItems { get; set; } = new();
    }
}
