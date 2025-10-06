using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SurveyBE.DTOs
{
    public class ItemDetailDTOs
    {
        public int ItemDetailId { get; set; }
        public int ItemId { get; set; }
        public string Value { get; set; } = string.Empty;
        public SurveyItemDTOs SurveyItem { get; set; } = null!;
    }
    public class ItemDetailCreateDTO
    {
        [Required(ErrorMessage = "Value wajib diisi")]
        public string Value { get; set; } = string.Empty;
    }
    public class ItemDetailUpdateDTO
    {
        [Required(ErrorMessage = "Value wajib diisi")]
        public string Value { get; set; } = string.Empty;
    }
}