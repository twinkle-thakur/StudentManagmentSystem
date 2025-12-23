using StudentManagement.Infrastructure;
using StudentManagement.Business.Configurations;
using StudentManagement.Data.Configurations;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        p => p.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

//DependencyContainer.ConfigureServices(
//    builder.Services,
//    builder.Configuration);


builder.Services.AddDataLayer(builder.Configuration);
builder.Services.AddBusinessLayer();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
   
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student Management API v1");
        c.RoutePrefix = "swagger"; // default
    });
}



app.UseCors("AllowAngular");


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
