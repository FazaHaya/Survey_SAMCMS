using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using SurveyFE.Models;

namespace SurveyFE.Pages.Survey
{
    public class SurveyListModel : PageModel
    {
        public List<SurveyDTO> Surveys { get; set; } = new List<SurveyDTO>();

        public void OnGet()
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:5087/");
                var response = client.GetAsync("api/Survey").Result;
                if (response.IsSuccessStatusCode)
                {
                    Surveys = response.Content.ReadFromJsonAsync<List<SurveyDTO>>().Result ?? new List<SurveyDTO>();
                }
            }
        }
    }
}