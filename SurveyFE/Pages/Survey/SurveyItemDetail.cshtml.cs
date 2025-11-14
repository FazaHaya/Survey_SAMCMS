using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SurveyFE.Models;
using System.Net.Http;
using System.Text.Json;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace SurveyFE.Pages.Survey
{
    public class SurveyItemDetailModel : PageModel
    {
        private readonly HttpClient _client;
        private readonly string apiBase = "http://localhost:5087/api";

        public SurveyItemDTO Item { get; set; } = new();
        public List<ItemDetailDTO> ItemDetails { get; set; } = new();

        [TempData] public string? Message { get; set; }
        [TempData] public string? MessageType { get; set; }

        public SurveyItemDetailModel()
        {
            _client = new HttpClient();
        }

        public void OnGet(string surveyId, int itemId, int? no)
        {
            ViewData["No"] = no ?? 0;

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            try
            {
                var itemResp = _client.GetAsync($"{apiBase}/SurveyItem/{surveyId}/items").Result;
                if (itemResp.IsSuccessStatusCode)
                {
                    var json = itemResp.Content.ReadAsStringAsync().Result;
                    var items = JsonSerializer.Deserialize<List<SurveyItemDTO>>(json, options);
                    Item = items?.FirstOrDefault(i => i.ItemId == itemId) ?? new();
                }

                var detailResp = _client.GetAsync($"{apiBase}/ItemDetail/{itemId}/details").Result;
                if (detailResp.IsSuccessStatusCode)
                {
                    var json = detailResp.Content.ReadAsStringAsync().Result;
                    ItemDetails = JsonSerializer.Deserialize<List<ItemDetailDTO>>(json, options) ?? new();
                }
            }
            catch (Exception ex)
            {
                Message = $"Error loading item details: {ex.Message}";
                MessageType = "error";
            }
        }

        public IActionResult OnPostSaveValue(string surveyId, int itemId, string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value))
                    return new JsonResult(new { success = false, message = "Value cannot be empty." });

                var data = new { Value = value };
                var response = _client.PostAsJsonAsync($"{apiBase}/ItemDetail/{itemId}/details", data).Result;

                if (response.IsSuccessStatusCode)
                    return new JsonResult(new { success = true, message = "Value saved successfully." });
                else
                    return new JsonResult(new { success = false, message = $"Failed to save value (HTTP {(int)response.StatusCode})." });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Server error: {ex.Message}" });
            }
        }
        public IActionResult OnPostUpdateValue(int itemDetailId, string value)
        {
            try
            {
                var data = new { Value = value };

                var response = _client.PutAsJsonAsync(
                    $"{apiBase}/ItemDetail/details/{itemDetailId}",
                    data
                ).Result;

                if (response.IsSuccessStatusCode)
                    return new JsonResult(new { success = true });

                return new JsonResult(new { success = false, message = "Failed to update value" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }
        public IActionResult OnPostDeleteValue(int itemDetailId, int itemId, string surveyId, bool partial = false)
        {
            try
            {
                var response = _client.DeleteAsync($"{apiBase}/ItemDetail/details/{itemDetailId}").Result;

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Item detail deleted successfully";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    TempData["Message"] = "Failed to delete item detail!";
                    TempData["MessageType"] = "error";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Server error while deleting item detail: {ex.Message}";
                TempData["MessageType"] = "error";
            }

            if (partial)
            {
                ViewData["Layout"] = null;
                OnGet(surveyId, itemId, null);
                return Page();
            }

            return RedirectToPage(new { surveyId = surveyId, itemId = itemId });
        }
    }
}
