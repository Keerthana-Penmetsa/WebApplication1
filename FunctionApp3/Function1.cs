using System;
using WebApplication1;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace StudentFunction;

public class GetStudentsFunction
{
    private readonly ILogger _logger;
    private readonly IStudentManager _studentManager;

    public GetStudentsFunction(ILoggerFactory loggerFactory, IStudentManager studentManager)
    {
        _logger = loggerFactory.CreateLogger<GetStudentsFunction>();
        _studentManager = studentManager;
    }

    [Function("GetStudents")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "getstudents")] HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);

        try
        {
            var students = await _studentManager.GetAllStudents();
            await response.WriteAsJsonAsync(students);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            response.StatusCode = HttpStatusCode.InternalServerError;
            await response.WriteStringAsync("Error occurred");
        }

        return response;
    }
}