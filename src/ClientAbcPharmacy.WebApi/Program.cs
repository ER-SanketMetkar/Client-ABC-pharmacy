using System.IO;
using ClientAbcPharmacy.Application.Interfaces;
using ClientAbcPharmacy.Application.Services;
using ClientAbcPharmacy.Domain.Interfaces;
using ClientAbcPharmacy.Infrastructure.Data;
using ClientAbcPharmacy.Infrastructure.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Client ABC Pharmacy API", Version = "v1" });
});

// Configure JSON Database context and repositories (persisted inside App_Data folder)
var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
builder.Services.AddSingleton(new JsonFileContext(dataDirectory));

builder.Services.AddScoped<IMedicineRepository, JsonMedicineRepository>();
builder.Services.AddScoped<ISaleRepository, JsonSaleRepository>();

// Configure application services
builder.Services.AddScoped<IMedicineService, MedicineService>();
builder.Services.AddScoped<ISaleService, SaleService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Client ABC Pharmacy API v1");
    });
}

// Serve SPA static files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
