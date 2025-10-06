using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SurveyBE.Data;
using SurveyBE.DTOs;
using SurveyBE.Models;

namespace SurveyBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyItemController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SurveyItemController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{surveyId}/items")]
        public ActionResult<List<SurveyItemDTOs>> GetSurveyItems(string surveyId)
        {
            var items = _context.SurveyItems
                .Where(si => si.SurveyId == surveyId)
                .Select(si => new SurveyItemDTOs
                {
                    ItemId = si.ItemId,
                    SurveyId = si.SurveyId,
                    ItemName = si.ItemName,
                    Description = si.Description,
                    ItemType = si.ItemType.ToString(),
                    Mandatory = si.Mandatory,
                    ItemDetails = si.ItemDetails.Select(id => new ItemDetailDTOs
                    {
                        ItemDetailId = id.ItemDetailId,
                        Value = id.Value
                    }).ToList(),
                    CanShowDetail = si.ItemType == SurveyItemType.CHECKBOX
                                || si.ItemType == SurveyItemType.DROPDOWN
                                || si.ItemType == SurveyItemType.OPTION
                })
                .ToList();

            return Ok(items);
        }
        [HttpPost("{surveyId}/items")]
        public ActionResult<SurveyItemDTOs> CreateSurveyItem(string surveyId, SurveyItemCreateDTO dto)
        {
            var survey = _context.Surveys.Find(surveyId);
            if (survey == null)
            {
                return NotFound("Survey not found");
            }

            if (!Enum.TryParse<SurveyItemType>(dto.ItemType, out var itemType))
            {
                return BadRequest("Invalid item type");
            }

            var newItem = new SurveyItem
            {
                ItemName = dto.ItemName,
                Description = dto.Description,
                ItemType = itemType,
                Mandatory = dto.Mandatory,
                SurveyId = surveyId
            };

            _context.SurveyItems.Add(newItem);
            _context.SaveChanges();

            var result = new SurveyItemDTOs
            {
                ItemId = newItem.ItemId,
                SurveyId = newItem.SurveyId,
                ItemName = newItem.ItemName,
                Description = newItem.Description,
                ItemType = newItem.ItemType.ToString(),
                Mandatory = newItem.Mandatory,
                ItemDetails = new List<ItemDetailDTOs>()
            };

            return CreatedAtAction(nameof(GetSurveyItems), new { surveyId = surveyId }, result);
        }
        [HttpPut("items/{itemId}")]
        public ActionResult UpdateSurveyItem(int itemId, SurveyItemUpdateDTO dto)
        {
            var item = _context.SurveyItems.Find(itemId);
            if (item == null)
            {
                return NotFound("Survey item not found");
            }

            if (!Enum.TryParse<SurveyItemType>(dto.ItemType, out var itemType))
            {
                return BadRequest("Invalid item type");
            }

            item.ItemName = dto.ItemName;
            item.Description = dto.Description;
            item.ItemType = itemType;
            item.Mandatory = dto.Mandatory;

            _context.SaveChanges();

            return NoContent();
        }
        [HttpDelete("items/{itemId}")]
        public ActionResult DeleteSurveyItem(int itemId)    
        {
            var item = _context.SurveyItems.Find(itemId);
            if (item == null)
            {
                return NotFound("Survey item not found");
            }

            _context.SurveyItems.Remove(item);
            _context.SaveChanges();

            return NoContent();
        }
    }
}