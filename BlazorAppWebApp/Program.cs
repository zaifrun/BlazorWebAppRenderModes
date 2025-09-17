using BlazorAppWebApp.Client.Pages;
using BlazorAppWebApp.Components;
using BlazorAppWebApp.MiddleWare;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();


builder.Services.AddScoped<IMessageWriter, LoggingMessageWriter>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorAppWebApp.Client._Imports).Assembly);


app.Use(async (context, next) =>
{
    var cultureQuery = context.Request.Query["culture"];
    if (!string.IsNullOrWhiteSpace(cultureQuery))
    {
        var culture = new CultureInfo(cultureQuery);

        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    // Call the next delegate/middleware in the pipeline.
    await next(context);
});

app.UseMyCustomMiddleware();


app.MapGet("/martin", () => "Hello World!");


/*
app.Run(async (context) =>
{
     await context.Response.WriteAsync(
         $"CurrentCulture.DisplayName: {CultureInfo.CurrentCulture.DisplayName}");
    
    Console.WriteLine($"CurrentCulture.DisplayName: {CultureInfo.CurrentCulture.DisplayName}");
 });
*/




app.Run();
