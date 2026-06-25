using Microsoft.AspNetCore.Mvc;
using TrainingDirectory.Api.Services;

namespace TrainingDirectory.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class TrainingDirectoryController : ControllerBase
{
    private readonly ITraineeService _iTraineeService;
     private readonly ILogger<TrainingDirectoryController> _logger;

    public TrainingDirectoryController(ITraineeService traineeService,ILogger<TrainingDirectoryController> logger)
    {
        _iTraineeService = traineeService;  
        _logger = logger;
    }

    /// <summary>
    /// Retrieves a Trainee with given Id.
    /// </summary>
    /// <remarks>
    /// Accessible only by **Admin** and **Trainee** roles.
    /// </remarks>
    /// <param name="id">Trainee Id</param>
    /// <response code="200">Returns Trainee with matching Id.</response>
    /// <response code="401">If the user is not authenticated.</response>
    /// <response code="403">If the user does not have the Admin or Trainee role.</response>
    [HttpGet("{id:int}")]
    public async Task<IResult> GetById(int id)
    {
        HttpResponseMessage httpResponseMessage = await _iTraineeService.GetById(id);
        _logger.LogInformation("Data fetched");
        string content = await httpResponseMessage.Content.ReadAsStringAsync();
        string contentType = httpResponseMessage.Content.Headers.ContentType?.MediaType?? "application/json".ToString();
        int statusCode = (int) httpResponseMessage.StatusCode;
        return Results.Content(content,contentType,statusCode:statusCode);
    }
}
