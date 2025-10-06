using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SurveyBE.DTOs
{
    public class SurveyItemDTOs
    {
        public int ItemId { get; set; }
        public string SurveyId { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public bool Mandatory { get; set; }
        public List<ItemDetailDTOs> ItemDetails { get; set; } = new List<ItemDetailDTOs>();

        public bool CanShowDetail{ get; set; }
    }
    public class SurveyItemCreateDTO
    {
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public bool Mandatory { get; set; }
    }
    public class SurveyItemUpdateDTO
    {
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public bool Mandatory { get; set; }
    }
}