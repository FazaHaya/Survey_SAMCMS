using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SurveyBE.DTOs
{
    public class ActivityItemDTOs
    {
        public string ActivityItemId { get; set; } = string.Empty;
        public string ActivityId { get; set; } = string.Empty;
        public string TypeItem { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
    public class ActivityItemCreateDTO
    {
        public string ActivityId { get; set; } = string.Empty;
        public string TypeItem { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
    public class ActivityItemUpdateDTO
    {
        public string TypeItem { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}