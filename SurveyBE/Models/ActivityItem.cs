using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SurveyBE.Models
{
    public enum TypeItem
    {
        CC2,
        CC6,
        CC7,
        CUS    
    }
    public class ActivityItem
    {
        [Key]
        public string ActivityItemId { get; set; } = Guid.NewGuid().ToString();
        [Required]
        public string ActivityId { get; set; } = string.Empty;
        [Required]
        public TypeItem typeItem { get; set; }
        [Required]
        public string ItemId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [JsonIgnore]
        public Activity? Activity { get; set; }
    }
}