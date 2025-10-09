using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SurveyBE.Models;

namespace SurveyBE.DTOs
{
    public class ActivityDTO
    {
        public string ActivityId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActivityOption { get; set; } = string.Empty;
        public string ActivityType { get; set; } = string.Empty;
        public string AreaId { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool Active { get; set; }
        public bool IsPhoto { get; set; }

        public List<ActivityItemDTOs>? ActivityItems { get; set; }
    }
    public class ActivityCreateDTO
    {
        public string ActivityId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ActivityOption ActivityOption { get; set; } 
        public ActivityType ActivityType { get; set; }
        public string AreaId { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool Active { get; set; }
        public bool IsPhoto { get; set; }
    }
    public class ActivityUpdateDTO
    {
        public string Description { get; set; } = string.Empty;
        public string ActivityOption { get; set; } = string.Empty;
        public string ActivityType { get; set; } = string.Empty;
        public string AreaId { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool Active { get; set; }
        public bool IsPhoto { get; set; }
    }
}