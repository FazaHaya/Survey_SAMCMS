using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SurveyBE.Models;

namespace SurveyBE.DTOs
{
    public class SurveyDTO
    {
        public string SurveyId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<SurveyItemDTOs> SurveyItems { get; set; } = new List<SurveyItemDTOs>();
    }   
    public class SurveyCreateDTO
    {
        public string SurveyId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
    public class SurveyUpdateDTO
    {
        public string SurveyId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}