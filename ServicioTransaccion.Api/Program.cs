//using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using ServicioTransaccion.Api.Data;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(opts =>
{
    opts.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TransaccionesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Netby")));

var productoBase = builder.Configuration.GetValue<string>("ServicioProducto:BaseUrl")?.TrimEnd('/');
builder.Services.AddHttpClient("ServicioProducto", client =>
{
    client.BaseAddress = new Uri(productoBase ?? "https://localhost:5001");  
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "ServicioTransaccion  v1");
	});
}

app.MapControllers();
app.Run();	
