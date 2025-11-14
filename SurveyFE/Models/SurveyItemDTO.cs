using System;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace SurveyFE.Models
{
    public enum SurveyItemType
    {
        TEXT,
        NUMBER,
        DATE,
        RATE,
        DROPDOWN,
        YESNO,
        IMAGE,
        OPTION,
        CHECKBOX,
        GEOTAGGING
    }
    public class SurveyItemDTO
    {
        [Key]
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
                
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public SurveyItemType ItemType { get; set; }
        public bool Mandatory { get; set; }
        public string SurveyId { get; set; } = string.Empty;
        public List<ItemDetailDTO> ItemDetails { get; set; } = new();
        public bool CanShowDetail { get; set; }
    }

    public class ItemDetailDTO
    {
        public int ItemDetailId { get; set; }
        public int ItemId { get; set; }
        public string Value { get; set; } = string.Empty;
    }   
}