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

    public class ItemDetailController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemDetailController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{itemId}/details")]
        public ActionResult<List<ItemDetailDTOs>> GetItemDetails(int itemId)
        {
            var details = _context.ItemDetails
                .Where(id => id.ItemId == itemId)
                .Select(id => new ItemDetailDTOs
                {
                    ItemDetailId = id.ItemDetailId,
                    ItemId = id.ItemId,
                    Value = id.Value
                })
                .ToList();

            return Ok(details);
        }
        [HttpPost("{itemId}/details")]
        public ActionResult<ItemDetailDTOs> CreateItemDetail(int itemId, ItemDetailCreateDTO dto)
        {
            var surveyItem = _context.SurveyItems.Find(itemId);
            if (surveyItem == null)
            {
                return NotFound("Survey item not found");
            }

            var newDetail = new ItemDetail
            {
                ItemId = itemId,
                Value = dto.Value
            };

            _context.ItemDetails.Add(newDetail);
            _context.SaveChanges();

            var resultDto = new ItemDetailDTOs
            {
                ItemDetailId = newDetail.ItemDetailId,
                ItemId = newDetail.ItemId,
                Value = newDetail.Value
            };

            return CreatedAtAction(nameof(GetItemDetails), new { itemId = itemId }, resultDto);
        }
        [HttpPut("details/{detailId}")]
        public ActionResult<ItemDetailDTOs> UpdateItemDetail(int detailId, ItemDetailCreateDTO dto)
        {
            var existingDetail = _context.ItemDetails.Find(detailId);
            if (existingDetail == null)
            {
                return NotFound("Item detail not found");
            }

            existingDetail.Value = dto.Value;
            _context.SaveChanges();

            var resultDto = new ItemDetailDTOs
            {
                ItemDetailId = existingDetail.ItemDetailId,
                ItemId = existingDetail.ItemId,
                Value = existingDetail.Value
            };

            return Ok(resultDto);
        }
        [HttpDelete("details/{detailId}")]
        public ActionResult DeleteItemDetail(int detailId)
        {
            var existingDetail = _context.ItemDetails.Find(detailId);
            if (existingDetail == null)
            {
                return NotFound("Item detail not found");
            }

            _context.ItemDetails.Remove(existingDetail);
            _context.SaveChanges();

            return NoContent();
        }
    }
}