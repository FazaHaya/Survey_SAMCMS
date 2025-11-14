using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SurveyFE.Models;

namespace SurveyFE.Pages.Survey
{
    public class SurveyPageModel : PageModel
    {
        private readonly HttpClient _client = new();
        private readonly string apiBaseUrl = "http://localhost:5087/api/SurveyItem";

        [BindProperty]
        public string SelectedSurveyId { get; set; } = string.Empty;

        [BindProperty]
        public string SelectedSurveyName { get; set; } = string.Empty;

        [BindProperty]
        public string SelectedSurveyDescription { get; set; } = string.Empty;

        [BindProperty]
        public DateTime SelectedSurveyStartDate { get; set; }

        [BindProperty]
        public DateTime SelectedSurveyEndDate { get; set; }

        public List<SurveyItemDTO> SurveyItems { get; set; } = new();

        [TempData]
        public string? Message { get; set; }
        [TempData]
        public string? MessageType { get; set; }

        public void OnGet(string? surveyId, string? name, string? description, DateTime? startDate, DateTime? endDate)
        {
            if (!string.IsNullOrEmpty(surveyId))
            {
                SelectedSurveyId = surveyId;
                SelectedSurveyName = name ?? string.Empty;
                SelectedSurveyDescription = description ?? string.Empty;
                SelectedSurveyStartDate = startDate ?? DateTime.MinValue;
                SelectedSurveyEndDate = endDate ?? DateTime.MinValue;

                try
                {
                    var response = _client.GetAsync($"http://localhost:5087/api/SurveyItem/{surveyId}/items").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var items = response.Content.ReadFromJsonAsync<List<SurveyItemDTO>>().Result;
                        if (items != null)
                            SurveyItems = items;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading survey items: {ex.Message}");
                }
            }
        }
        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(SelectedSurveyName))
            {
                Message = "Survey name is required.";
                MessageType = "error";
                return Page();
            }

            var survey = new SurveyDTO
            {
                SurveyId = SelectedSurveyId,
                Name = SelectedSurveyName?.Trim() ?? string.Empty,
                Description = string.IsNullOrWhiteSpace(SelectedSurveyDescription) ? "-" : SelectedSurveyDescription.Trim(),
                StartDate = SelectedSurveyStartDate == DateTime.MinValue ? DateTime.Now : SelectedSurveyStartDate,
                EndDate = SelectedSurveyEndDate == DateTime.MinValue ? DateTime.Now.AddDays(7) : SelectedSurveyEndDate
            };

            using var client = new HttpClient();

            bool isNewSurvey;

            var check = client.GetAsync($"http://localhost:5087/api/Survey/{SelectedSurveyId}").Result;
            if (check.IsSuccessStatusCode)
            {
                isNewSurvey = false;
            }
            else
            {
                isNewSurvey = true;
            }

            HttpResponseMessage response = isNewSurvey
                ? client.PostAsJsonAsync("http://localhost:5087/api/Survey", survey).Result
                : client.PutAsJsonAsync($"http://localhost:5087/api/Survey/{SelectedSurveyId}", survey).Result;

            if (response.IsSuccessStatusCode)
            {
                Message = isNewSurvey
                    ? "Survey created success."
                    : "Survey updated success.";
                MessageType = "success";
                ClearForm();

                return RedirectToPage("/Survey/SurveyPage");
            }
            else
            {
                var serverMessage = response.Content.ReadAsStringAsync().Result;
                Message = $"Failed to save survey. Server said: {serverMessage}";
                MessageType = "error";
                return Page();
            }
        }
        public IActionResult OnPostDelete()
        {
            if (string.IsNullOrEmpty(SelectedSurveyId))
            {
                Message = "Survey ID is required.";
                MessageType = "error";
                return Page();
            }

            using var client = new HttpClient();
            var response = client.DeleteAsync($"http://localhost:5087/api/Survey/{SelectedSurveyId}").Result;

            if (response.IsSuccessStatusCode)
            {
                Message = "Survey deleted success.";
                MessageType = "success";
                ClearForm();

                return RedirectToPage("/Survey/SurveyPage");
            }
            else
            {
                Message = "Failed to delete survey.";
                MessageType = "error";
                return Page();
            }
        }
        public IActionResult OnPostAddItem(string SurveyId, string ItemName, string ItemDescription, string ItemType, bool Mandatory)
        {
            try
            {
                var newItem = new
                {
                    ItemName = ItemName,
                    Description = ItemDescription,
                    ItemType = ItemType,
                    Mandatory = Mandatory
                };

                var response = _client.PostAsJsonAsync($"http://localhost:5087/api/SurveyItem/{SurveyId}/items", newItem).Result;

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Item added success.";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    var err = response.Content.ReadAsStringAsync().Result;
                    TempData["Message"] = $"Failed to add item. Server said: {err}";
                    TempData["MessageType"] = "error";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Server error while adding item: {ex.Message}";
                TempData["MessageType"] = "error";
            }

            return RedirectToPage(new
            {
                surveyId = SurveyId,
                name = SelectedSurveyName,
                description = SelectedSurveyDescription,
                startDate = SelectedSurveyStartDate.ToString("yyyy-MM-dd"),
                endDate = SelectedSurveyEndDate.ToString("yyyy-MM-dd")
            });
        }
        public IActionResult OnPostUpdateItem(int ItemId, string SurveyId, string ItemName, string ItemDescription, string ItemType, bool Mandatory)
        {
            try
            {
                var updatedItem = new
                {
                    ItemName,
                    Description = ItemDescription,
                    ItemType,
                    Mandatory = Mandatory
                };

                var response = _client.PutAsJsonAsync($"http://localhost:5087/api/SurveyItem/items/{ItemId}", updatedItem).Result;

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Item updated success.";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    var err = response.Content.ReadAsStringAsync().Result;
                    TempData["Message"] = $"Failed to update item. Server said: {err}";
                    TempData["MessageType"] = "error";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Server error while updating item: {ex.Message}";
                TempData["MessageType"] = "error";
            }

            return RedirectToPage(new
            {
                surveyId = SurveyId,
                name = SelectedSurveyName,
                description = SelectedSurveyDescription,
                startDate = SelectedSurveyStartDate.ToString("yyyy-MM-dd"),
                endDate = SelectedSurveyEndDate.ToString("yyyy-MM-dd")
            });
        }
        public IActionResult OnPostDeleteItem(int ItemId, string SurveyId, string SelectedSurveyName, string SelectedSurveyDescription, string SelectedSurveyStartDate, string SelectedSurveyEndDate)
        {
            var response = _client.DeleteAsync($"http://localhost:5087/api/SurveyItem/items/{ItemId}").Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Item deleted success.";
                TempData["MessageType"] = "success";
            }
            else
            {
                TempData["Message"] = "Failed to deleted item.";
                TempData["MessageType"] = "error";
            }
            return RedirectToPage(new
            {
                surveyId = SurveyId,
                name = SelectedSurveyName,
                description = SelectedSurveyDescription,
                startDate = SelectedSurveyStartDate.ToString("yyyy-MM-dd"),
                endDate = SelectedSurveyEndDate.ToString("yyyy-MM-dd")
            });
        }
        private void ClearForm()
        {
            SelectedSurveyId = string.Empty;
            SelectedSurveyName = string.Empty;
            SelectedSurveyDescription = string.Empty;
            SelectedSurveyStartDate = DateTime.MinValue;
            SelectedSurveyEndDate = DateTime.MinValue;
        }
    }
}