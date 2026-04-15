using DeliciousApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<DeliciousContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Deliciousdb") ?? throw new InvalidOperationException("Connection string 'MilkStoreContext' not found.")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.MapGet("/", () =>"Hello Service");


app.Run();


