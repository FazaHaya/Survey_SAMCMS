using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SurveyBE.Data;
using SurveyBE.Models;
using SurveyBE.DTOs;

namespace SurveyBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityItemController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ActivityItemController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public ActionResult<IEnumerable<ActivityItemDTOs>> GetAll()
        {
            var items = _context.ActivityItems.ToList();

            var result = items.Select(i => new ActivityItemDTOs
            {
                ActivityItemId = i.ActivityItemId,
                ActivityId = i.ActivityId,
                TypeItem = i.typeItem.ToString(),
                ItemId = i.ItemId,
                Description = i.Description
            }).ToList();

            return Ok(result);
        }
        [HttpGet("{id}")]
        public ActionResult<ActivityItemDTOs> GetById(string id)
        {
            var item = _context.ActivityItems.FirstOrDefault(x => x. ItemId == id);
            if (item == null)
                return NotFound();

            var dto = new ActivityItemDTOs
            {
                ActivityItemId = item.ActivityItemId,
                ActivityId = item.ActivityId,
                TypeItem = item.typeItem.ToString(),
                ItemId = item.ItemId,
                Description = item.Description
            };

            return Ok(dto);
        }
        [HttpPost]
        public ActionResult<ActivityItemDTOs> Create(ActivityItemCreateDTO dto)
        {
            var entity = new ActivityItem
            {
                ActivityItemId = Guid.NewGuid().ToString(),
                ActivityId = dto.ActivityId,
                typeItem = Enum.Parse<TypeItem>(dto.TypeItem),
                ItemId = dto.ItemId,
                Description = dto.Description ?? string.Empty
            };

            _context.ActivityItems.Add(entity);
            _context.SaveChanges();

            var result = new ActivityItemDTOs
            {
                ActivityItemId = entity.ActivityItemId,
                ActivityId = entity.ActivityId,
                TypeItem = entity.typeItem.ToString(),
                ItemId = entity.ItemId,
                Description = entity.Description
            };

            return CreatedAtAction(nameof(GetById), new { id = result.ActivityItemId }, result);
        }
        [HttpPut("{id}")]
        public IActionResult Update(string id, ActivityItemUpdateDTO dto)
        {
            var existing = _context.ActivityItems.FirstOrDefault(x => x.ActivityItemId == id);
            if (existing == null)
                return NotFound();

            existing.typeItem = Enum.Parse<TypeItem>(dto.TypeItem);
            existing.ItemId = dto.ItemId;
            existing.Description = dto.Description ?? string.Empty;

            _context.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var existing = _context.ActivityItems.FirstOrDefault(x => x.ActivityItemId == id);
            if (existing == null)
                return NotFound();

            _context.ActivityItems.Remove(existing);
            _context.SaveChanges();
            return NoContent();
        }
    }
}