var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/sales-report", async (context) =>
{
    await context.Response.WriteAsync("sales-report");
});


app.MapGet("sales/report/{month}/text", async (context) =>
{
    string? month = Convert.ToString(context.Request.RouteValues["month"]);
    await context.Response.WriteAsJsonAsync($"report for {month}");
});

app.MapGet("sales/report/{year}/{month=jan}", async (context) =>
{
    string? month = Convert.ToString(context.Request.RouteValues["month"]);
    string? yr = Convert.ToString(context.Request.RouteValues["year"]);
    await context.Response.WriteAsJsonAsync("report for " + month + "year:" + yr);
});



app.MapGet("user/account/{userid?}", async (context) =>
{
    await context.Response.WriteAsync("i am user acoont");
});
app.MapFallback(async (context) =>
{
    string path = context.Request.Path;
    await context.Response.WriteAsync($"request at  {path}");
});


app.MapGet("home/index/user/{name:alpha}", async (context) =>
{
    string? name = Convert.ToString(context.Request.RouteValues["name"]);
    await context.Response.WriteAsync($"this time route value={name}");
});

app.MapGet("user/{id:range(100,2000)}", async (context) =>
{
    int id = Convert.ToInt32(context.Request.RouteValues["id"]);
    await context.Response.WriteAsync($"this time route value={id}");
});


app.MapGet("user/{id:guid}", async (context) =>
{
    string? id = Convert.ToString(context.Request.RouteValues["id"]);
    await context.Response.WriteAsync($"this time route value={id}");
});



app.MapGet("user/{month:Month}", async (context) =>
{
    string? month = Convert.ToString(context.Request.RouteValues["month"]);
    await context.Response.WriteAsync($"this time route value={month}");
});





app.Run();
