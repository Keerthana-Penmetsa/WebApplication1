using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FunctionApp4.HTTPTrigger;

public class StudentHttpTrigger
{
    private readonly ILogger<StudentHttpTrigger> _logger;
   
    private static readonly HttpClient _httpClient = new HttpClient();

    public StudentHttpTrigger(ILogger<StudentHttpTrigger> logger)
    {
        _logger = logger;
    }

    [Function("GetStudentByIdTrigger")]
    public async Task<IActionResult> Run(
    [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req)
    {
        string id = req.Query["id"];

        if (string.IsNullOrEmpty(id))
        {
            return new BadRequestObjectResult("Please pass a student id on the query string");
        }

        _logger.LogInformation($"Processing request for Student ID: {id}");

        try
        {
            string baseUrl = "https://localhost:44367/Student/getbyid?id=";
            string fullUrl = $"{baseUrl}{id}";

            HttpResponseMessage response = await _httpClient.GetAsync(fullUrl);

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                return new OkObjectResult(content);
            }

            return new StatusCodeResult((int)response.StatusCode);
        }
        catch (System.Exception ex)
        {
            _logger.LogError($"API Error: {ex.Message}");
            return new StatusCodeResult(500);
        }
    }
}