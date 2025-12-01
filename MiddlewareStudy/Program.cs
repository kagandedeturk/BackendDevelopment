var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// app.Run(async context =>
// {
//     await context.Response.WriteAsync("Hello world");
// });

// app.Use(async (context, next) =>
// {
//     var logger = app.Services.GetRequiredService<ILogger<Program>>();
//     logger.LogInformation($"Request Host: {context.Request.Host}");
//     logger.LogInformation("My middleware - before");
//     await next(context);
//     logger.LogInformation("My middleware - after");
//     logger.LogInformation($"Response StatusCode: {context.Response.StatusCode}");
// });

app.Use(async (context, next) =>
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation($"ClientName HttpHeader in Middleware 1: {context.Request.Headers["ClientName"]}");
    logger.LogInformation("Add a ClientName HttpHeader in Middleware 1");
    context.Request.Headers.TryAdd("ClientName", "MacOS");
    logger.LogInformation("My middleware 1 - before");
    await next(context);
    logger.LogInformation("My middleware 1 - after");
    logger.LogInformation($"Response StatusCode in Middleware 1: {context.Response.StatusCode}");
});

app.Use(async (context, next) =>
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation($"ClientName HttpHeader in Middleware 2: {context.Request.Headers["ClientName"]}");
    logger.LogInformation("My middleware 2 - before");
    await next(context);
    logger.LogInformation("My middleware 2 - after");
    logger.LogInformation($"Response StatusCode in Middleware 2: {context.Response.StatusCode}");
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
