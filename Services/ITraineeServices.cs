using TrainingDirectory.Api.DTO;

namespace TrainingDirectory.Api.Services;

public interface ITraineeService
{
    Task<HttpResponseMessage> GetById(string id);
    
}