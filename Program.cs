using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Services;

var builder =
    WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler =

            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services
    .AddScoped<
        IOrderService,
        OrderService
    >();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite("DataSource=productos.db"));

var app =
    builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProductService API V1");

    c.RoutePrefix = "swagger";
});

app.UseAuthorization();
app.MapControllers();
app.Run();