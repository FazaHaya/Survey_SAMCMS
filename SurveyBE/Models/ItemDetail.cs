using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SurveyBE.Models
{
    public class ItemDetail
    {
        public int ItemDetailId { get; set; }
        public int ItemId { get; set; }
        public string Value { get; set; } = string.Empty;

        public SurveyItem SurveyItem { get; set; } = null!;
    }
}