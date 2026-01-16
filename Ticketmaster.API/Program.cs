using Domain.Ports;
using Infrastructure.Adapters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("TicketmasterCORS", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("Content-Disposition");
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IExcelService, ClosedXmlAdapter>();
builder.Services.AddScoped<IEmailService, ConsoleEmailAdapter>();
builder.Services.AddScoped<ITransactionRepository, MockTransactionRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();
app.UseCors("TicketmasterCORS"); 
app.UseAuthorization();
app.MapControllers();
app.Run();