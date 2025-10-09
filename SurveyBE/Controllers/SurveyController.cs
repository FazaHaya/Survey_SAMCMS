using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveyBE.Data;
using SurveyBE.DTOs;
using SurveyBE.Models;

namespace SurveyBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SurveyController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<SurveyDTO>> GetSurveys()
        {
            var surveys = _context.Surveys
                .Include(s => s.SurveyItems)
                    .ThenInclude(i => i.ItemDetails)
                .Select(s => new SurveyDTO
                {
                    SurveyId = s.SurveyId,
                    Name = s.Name,
                    Description = s.Description,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,

                    SurveyItems = s.SurveyItems.Select(item => new SurveyItemDTOs
                    {
                        ItemId = item.ItemId,
                        SurveyId = item.SurveyId,
                        ItemName = item.ItemName,
                        Description = item.Description,
                        ItemType = item.ItemType.ToString(),
                        Mandatory = item.Mandatory,

                        ItemDetails = item.ItemDetails.Select(detail => new ItemDetailDTOs
                        {
                            ItemDetailId = detail.ItemDetailId,
                            ItemId = detail.ItemId,
                            Value = detail.Value
                        }).ToList()
                    }).ToList()
                })
                .ToList();

            return Ok(surveys);
        }

        [HttpGet("{id}")]
        public ActionResult<SurveyDTO> GetSurvey(string id)
        {
            var survey = _context.Surveys
                .Include(s => s.SurveyItems)
                    .ThenInclude(i => i.ItemDetails)
                .Where(s => s.SurveyId == id)
                .Select(s => new SurveyDTO
                {
                    SurveyId = s.SurveyId,
                    Name = s.Name,
                    Description = s.Description,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,

                    SurveyItems = s.SurveyItems.Select(item => new SurveyItemDTOs
                    {
                        ItemId = item.ItemId,
                        SurveyId = item.SurveyId,
                        ItemName = item.ItemName,
                        Description = item.Description,
                        ItemType = item.ItemType.ToString(),
                        Mandatory = item.Mandatory,

                        ItemDetails = item.ItemDetails.Select(detail => new ItemDetailDTOs
                        {
                            ItemDetailId = detail.ItemDetailId,
                            ItemId = detail.ItemId,
                            Value = detail.Value
                        }).ToList()
                    }).ToList()
                })
                .FirstOrDefault();

            if (survey == null)
                return NotFound($"Survey dengan ID {id} tidak ditemukan.");

            return Ok(survey);
        }

        [HttpPost]
        public ActionResult<SurveyDTO> CreateSurvey(SurveyCreateDTO surveyCreateDTO)
        {
            var existingSurvey = _context.Surveys
                .FirstOrDefault(s => s.SurveyId == surveyCreateDTO.SurveyId);

            if (existingSurvey != null)
                return BadRequest(new { message = "Survey Id sudah digunakan" });

            var newSurvey = new Survey
            {
                SurveyId = surveyCreateDTO.SurveyId,
                Name = surveyCreateDTO.Name,
                Description = surveyCreateDTO.Description,
                StartDate = surveyCreateDTO.StartDate,
                EndDate = surveyCreateDTO.EndDate
            };

            _context.Surveys.Add(newSurvey);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetSurvey), new { id = newSurvey.SurveyId }, newSurvey);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateSurvey(string id, SurveyUpdateDTO surveyUpdateDTO)
        {
            var survey = _context.Surveys.Find(id);
            if (survey == null)
                return NotFound(new { message = "Survey tidak ditemukan" });

            survey.Name = surveyUpdateDTO.Name;
            survey.Description = surveyUpdateDTO.Description;
            survey.StartDate = surveyUpdateDTO.StartDate;
            survey.EndDate = surveyUpdateDTO.EndDate;

            _context.SaveChanges();
            return Ok(new { message = "Survey berhasil diupdate" });
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteSurvey(string id)
        {
            var survey = _context.Surveys
                .Include(s => s.SurveyItems)
                .ThenInclude(i => i.ItemDetails)
                .FirstOrDefault(s => s.SurveyId == id);

            if (survey == null)
                return NotFound(new { message = "Survey tidak ditemukan" });

            _context.Surveys.Remove(survey);
            _context.SaveChanges();

            return Ok(new { message = "Survey berhasil dihapus" });
        }
    }
}
