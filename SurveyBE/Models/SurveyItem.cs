using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SurveyBE.Models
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
    public class SurveyItem
    {
        [Key]
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public SurveyItemType ItemType { get; set; }
        public bool Mandatory { get; set; }

        public string SurveyId { get; set; } = string.Empty;
        public Survey Survey { get; set; } = null!; 
        public List<ItemDetail> ItemDetails { get; set; } = new List<ItemDetail>();
    }
}