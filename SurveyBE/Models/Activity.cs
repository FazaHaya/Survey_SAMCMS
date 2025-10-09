using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SurveyBE.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ActivityOption
    {
        POM,
        MSS,
        BUY1GET1,
        MULTIBUY_DISCOUNT,
        BANDED,
        DIGITAL_PROMO
    }
    
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ActivityType
    {
        PROMO,
        KOMPETITOR
    }
    public class Activity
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

        public ICollection<ActivityItem> ActivityItems { get; set; } = new List<ActivityItem>();    
    }
}