using System.Net;
using System.Text.Json.Serialization;
using Microsoft.OpenApi;
using TrainingDirectory.Api.Services;
using Polly;
using Polly.Fallback;
using Microsoft.Extensions.Http.Resilience;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var ApiSettings = builder.Configuration.GetSection("ApiSettings");
builder.Services.AddHttpClient("TraineeManagementClient", client =>
{
    client.BaseAddress = new Uri(ApiSettings["TraineeManagementBaseUrl"]!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(int.Parse(ApiSettings["Timeout"]!));
}).AddResilienceHandler("CustomStandardPipeline", pipelineBuilder =>
    {
        pipelineBuilder.AddFallback(new FallbackStrategyOptions<HttpResponseMessage>
        {
            ShouldHandle = args => ValueTask.FromResult(
        args.Outcome.Result?.StatusCode == HttpStatusCode.InternalServerError ||
        args.Outcome.Result?.StatusCode == HttpStatusCode.ServiceUnavailable ||
        args.Outcome.Exception is HttpRequestException),

            FallbackAction = _ => ValueTask.FromResult(Outcome.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"status\":\"Fallback\",\"data\":\"Service Unavailable\"}", System.Text.Encoding.UTF8, "application/json")
            }))
        });

        pipelineBuilder.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 3,
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
            ShouldHandle = args =>
            {
                var res = args.Outcome.Result;
                var method = res?.RequestMessage?.Method;

                if (res?.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                    return ValueTask.FromResult(false);

                bool isSafeAndTransient = (method == HttpMethod.Get || method == HttpMethod.Put) &&
                       (res?.StatusCode is HttpStatusCode.InternalServerError or HttpStatusCode.ServiceUnavailable or HttpStatusCode.RequestTimeout
                        || args.Outcome.Exception is HttpRequestException);

                return ValueTask.FromResult(isSafeAndTransient);
            }
        });

        pipelineBuilder.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
        {
            FailureRatio = 0.5,
            SamplingDuration = TimeSpan.FromSeconds(10),
            MinimumThroughput = 4,
            BreakDuration = TimeSpan.FromSeconds(15)
        });

        // pipelineBuilder.AddTimeout(TimeSpan.FromSeconds(3));
    });

builder.Services.AddScoped<ITraineeService, TraineeService>();

builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });
});

builder.Services.AddControllers().AddJsonOptions(options =>
   {
       options.AllowInputFormatterExceptionMessages = false;
       options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
   }
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
