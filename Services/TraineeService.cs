using System.Net;
using System.Text.Json;

namespace TrainingDirectory.Api.Services;

public class TraineeService : ITraineeService
{   
    public readonly ILogger<TraineeService> _logger;
    public TraineeService(ILogger<TraineeService> logger)
    {
        _logger = logger;
    }
    public const string clientName = "TraineeManagementClient";
    public async Task<HttpResponseMessage> GetById(string id)
    {
        _logger.LogInformation("correlation Id obtained Id: {}",id);
        return new HttpResponseMessage(HttpStatusCode.Accepted)
        {
            Content = new StringContent("correlation id obtained")
        };
    }


}