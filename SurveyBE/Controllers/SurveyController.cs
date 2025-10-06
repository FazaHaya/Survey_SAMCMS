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
                .Select(s => new SurveyDTO
                {
                    SurveyId = s.SurveyId,
                    Name = s.Name,
                    Description = s.Description,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate
                })
                .ToList();

            return Ok(surveys);
        }

       [HttpGet("{id}")]
        public ActionResult<SurveyDTO> GetSurvey(string id)
        {
            var survey = _context.Surveys
                .Where(s => s.SurveyId == id)
                .Select(s => new SurveyDTO
                {
                    SurveyId = s.SurveyId,
                    Name = s.Name,
                    Description = s.Description,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate
                })
                .FirstOrDefault();

            if (survey == null) return NotFound($"Survey with ID {id} not found.");

            return Ok(survey);
        }

        [HttpPost]
        public ActionResult<SurveyDTO> CreateSurvey(SurveyCreateDTO surveyCreateDTO)
        {
            var existingSurvey = _context.Surveys.FirstOrDefault(s => s.SurveyId == surveyCreateDTO.SurveyId);
            if (existingSurvey != null)
            {
                return BadRequest(new { message = "Survey Id sudah digunakan" });
            }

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
        public ActionResult<SurveyDTO> UpdateSurvey(string id, SurveyUpdateDTO surveyUpdateDTO)
        {
            var survey = _context.Surveys.Find(id);
            if (survey == null || id != surveyUpdateDTO.SurveyId)
            {
                return BadRequest(new { message = "Survey ID tidak dapat diupdate" });
            }

            survey.Name = surveyUpdateDTO.Name;
            survey.Description = surveyUpdateDTO.Description;
            survey.StartDate = surveyUpdateDTO.StartDate;
            survey.EndDate = surveyUpdateDTO.EndDate;

            _context.SaveChanges();

            var updatedSurvey = new SurveyDTO
            {
                SurveyId = survey.SurveyId,
                Name = survey.Name,
                Description = survey.Description,
                StartDate = survey.StartDate,
                EndDate = survey.EndDate
            };

            return Ok(updatedSurvey);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteSurvey(string id)
        {
            var survey = _context.Surveys.Find(id);
            if (survey == null) return NotFound();

            _context.Surveys.Remove(survey);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
