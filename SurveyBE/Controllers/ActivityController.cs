using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SurveyBE.Data;
using SurveyBE.Models;
using SurveyBE.DTOs;
using Microsoft.EntityFrameworkCore;

namespace SurveyBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ActivityController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<ActivityDTO>> GetActivities()
        {
            var activities = _context.Activities
                .Include(a => a.ActivityItems)
                .Select(a => new ActivityDTO
                {
                    ActivityId = a.ActivityId,
                    Description = a.Description,
                    ActivityOption = a.ActivityOption.ToString(),
                    ActivityType = a.ActivityType.ToString(),
                    AreaId = a.AreaId,
                    FromDate = a.FromDate,
                    ToDate = a.ToDate,
                    Active = a.Active,
                    IsPhoto = a.IsPhoto,
                    ActivityItems = a.ActivityItems.Select(ai => new ActivityItemDTOs
                    {
                        ActivityItemId = ai.ActivityItemId,
                        ActivityId = ai.ActivityId,
                        TypeItem = ai.typeItem.ToString(),
                        ItemId = ai.ItemId,
                        Description = ai.Description
                    }).ToList()
                })
                .ToList();

            return Ok(activities);
        }

        [HttpGet("{id}")]
        public ActionResult<ActivityDTO> GetActivity(string id)
        {
            var activity = _context.Activities
                .Include(a => a.ActivityItems)
                .Where(a => a.ActivityId == id)
                .Select(a => new ActivityDTO
                {
                    ActivityId = a.ActivityId,
                    Description = a.Description,
                    ActivityOption = a.ActivityOption.ToString(),
                    ActivityType = a.ActivityType.ToString(),
                    AreaId = a.AreaId,
                    FromDate = a.FromDate,
                    ToDate = a.ToDate,
                    Active = a.Active,
                    IsPhoto = a.IsPhoto,
                    ActivityItems = a.ActivityItems.Select(ai => new ActivityItemDTOs
                    {
                        ActivityItemId = ai.ActivityItemId,
                        ActivityId = ai.ActivityId,
                        TypeItem = ai.typeItem.ToString(),
                        ItemId = ai.ItemId,
                        Description = ai.Description
                    }).ToList()
                })
                .FirstOrDefault();

            if (activity == null)
                return NotFound($"Activity with ID {id} not found");

            return Ok(activity);
        }

        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        public ActionResult<ActivityDTO> CreateActivity([FromBody] ActivityCreateDTO activityCreateDTO)
        {
            if (activityCreateDTO == null)
                return BadRequest("Body request tidak boleh kosong");

            var existing = _context.Activities.FirstOrDefault(a => a.ActivityId == activityCreateDTO.ActivityId);
            if (existing != null)
                return BadRequest(new { message = "ActivityId sudah digunakan" });

            var newActivity = new Activity
            {
                ActivityId = activityCreateDTO.ActivityId,
                Description = activityCreateDTO.Description,
                ActivityOption = activityCreateDTO.ActivityOption,
                ActivityType = activityCreateDTO.ActivityType,
                AreaId = activityCreateDTO.AreaId,
                FromDate = activityCreateDTO.FromDate,
                ToDate = activityCreateDTO.ToDate,
                Active = activityCreateDTO.Active,
                IsPhoto = activityCreateDTO.IsPhoto
            };

            _context.Activities.Add(newActivity);
            _context.SaveChanges();

            var activityDTO = new ActivityDTO
            {
                ActivityId = newActivity.ActivityId,
                Description = newActivity.Description,
                ActivityOption = newActivity.ActivityOption.ToString(),
                ActivityType = newActivity.ActivityType.ToString(),
                AreaId = newActivity.AreaId,
                FromDate = newActivity.FromDate,
                ToDate = newActivity.ToDate,
                Active = newActivity.Active,
                IsPhoto = newActivity.IsPhoto
            };

            return CreatedAtAction(nameof(GetActivity), new { id = newActivity.ActivityId }, activityDTO);
        }

        [HttpPut("{id}")]
        public ActionResult<ActivityDTO> UpdateActivity(string id, [FromBody] ActivityUpdateDTO activityUpdateDTO)
        {
            if (activityUpdateDTO == null)
                return BadRequest("Body request tidak boleh kosong");

            var activity = _context.Activities.FirstOrDefault(a => a.ActivityId == id);
            if (activity == null)
                return NotFound($"Activity dengan ID {id} tidak ditemukan");

            try
            {
                if (!Enum.TryParse<ActivityOption>(activityUpdateDTO.ActivityOption, out var option))
                    return BadRequest($"Invalid ActivityOption: {activityUpdateDTO.ActivityOption}");

                if (!Enum.TryParse<ActivityType>(activityUpdateDTO.ActivityType, out var type))
                    return BadRequest($"Invalid ActivityType: {activityUpdateDTO.ActivityType}");

                activity.Description = activityUpdateDTO.Description;
                activity.ActivityOption = option;
                activity.ActivityType = type;
                activity.AreaId = activityUpdateDTO.AreaId;
                activity.FromDate = activityUpdateDTO.FromDate;
                activity.ToDate = activityUpdateDTO.ToDate;
                activity.Active = activityUpdateDTO.Active;
                activity.IsPhoto = activityUpdateDTO.IsPhoto;

                _context.SaveChanges();

                var updatedDTO = new ActivityDTO
                {
                    ActivityId = activity.ActivityId,
                    Description = activity.Description,
                    ActivityOption = activity.ActivityOption.ToString(),
                    ActivityType = activity.ActivityType.ToString(),
                    AreaId = activity.AreaId,
                    FromDate = activity.FromDate,
                    ToDate = activity.ToDate,
                    Active = activity.Active,
                    IsPhoto = activity.IsPhoto
                };

                return Ok(updatedDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Terjadi error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteActivity(string id)
        {
            var activity = _context.Activities.FirstOrDefault(a => a.ActivityId == id);
            if (activity == null)
                return NotFound($"Activity dengan Id {id} tidak ditemukan");

            _context.Activities.Remove(activity);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
