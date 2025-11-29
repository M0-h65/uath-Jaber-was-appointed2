// Project: MohammedAlSheibaniRouterManager
// Author: Mohammed Al Sheibani
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<MohammedAlSheibani.Net.RouterManager.MohammedAlSheibaniRouterManager>();
builder.Services.AddTransient<Pages.HomePage>();

var app = builder.Build();

// Register routes
var router = app.Services.GetRequiredService<MohammedAlSheibani.Net.RouterManager.MohammedAlSheibaniRouterManager>();
router.Register("GET", "/", typeof(Pages.HomePage), "Index");
router.Register("GET", "/home/index", typeof(Pages.HomePage), "Index");
router.Register("POST", "/home/post", typeof(Pages.HomePage), "PostData");

app.Map("{**slug}", async context =>
{
    var handled = await router.ExecuteAsync(context);
    if (!handled)
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Not Found");
    }
});

app.Run();
