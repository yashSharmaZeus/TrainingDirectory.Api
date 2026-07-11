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


if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
