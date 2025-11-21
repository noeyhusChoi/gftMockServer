using gtfMockServer.Mock;
using gtfMockServer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<KioskMockDataList>();
builder.Services.AddScoped<IApiService, ApiService>();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); 
// app.UseAuthorization(); 

app.MapControllers();

app.Run();