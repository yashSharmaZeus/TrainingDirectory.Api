using System.Net;
using System.Text.Json;
using Polly.CircuitBreaker;
using TrainingDirectory.Api.DTO;

namespace TrainingDirectory.Api.Services;

public class TraineeService : ITraineeService
{
    public const string clientName = "TraineeManagementClient";
    private readonly IHttpClientFactory _httpClientFactory;

    public TraineeService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    public async Task<HttpResponseMessage> GetById(int id)
    {
        HttpClient client = _httpClientFactory.CreateClient(clientName);
        try
        {
            HttpResponseMessage response = await client.GetAsync($"/api/Trainees/{id}");
            return response;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            return new HttpResponseMessage(HttpStatusCode.GatewayTimeout)
            {
                Content = new StringContent("The remote server took too long to respond.")
            };
        }
        catch(BrokenCircuitException ex)
        {   
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                Content = new StringContent($"Circuit broken : {ex.Message}")
            };
        }
        catch (HttpRequestException ex)
        {
            var statusCode = ex.StatusCode ?? HttpStatusCode.InternalServerError;
            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent($"Network or server error: {ex.Message}")
            };
        }

    }


}