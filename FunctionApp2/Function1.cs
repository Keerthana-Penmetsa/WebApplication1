using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using WebApplication1;

public class TimeTriggerFunction
{
    private readonly ILogger _logger;
    private readonly IStudentManager _studentManager;

    public TimeTriggerFunction(ILoggerFactory loggerFactory, IStudentManager studentManager)
    {
        _logger = loggerFactory.CreateLogger<TimeTriggerFunction>();
        _studentManager = studentManager;
    }

    [Function("TimeTriggerFunction")]
    public async Task Run([TimerTrigger("0 */1 * * * *")] TimerInfo timer)
    {
        _logger.LogInformation($"Function started at: {DateTime.Now}");

        try
        {
            var students = await _studentManager.GetAllStudents();

            if (students == null || students.Count == 0)
            {
                _logger.LogWarning("No students found!");
                return;
            }

            foreach (var student in students)
            {
                _logger.LogInformation($"ID: {student.Id}, Name: {student.Name}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error: {ex.Message}");
        }
    }
}