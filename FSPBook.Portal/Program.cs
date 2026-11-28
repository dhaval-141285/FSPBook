using FSPBook.Data;
using FSPBook.Services;
using FSPBook.Utilities;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<Context>(options => options.UseInMemoryDatabase("FSPBookDataBase"));
builder.Services.Configure<NewsApiOptions>(builder.Configuration.GetSection(NewsApiOptions.SectionName));
builder.Services.AddScoped<PostFeedService>();

var newsApiBaseUrl = builder.Configuration[$"{NewsApiOptions.SectionName}:BaseUrl"];
if (string.IsNullOrWhiteSpace(newsApiBaseUrl))
{
    throw new InvalidOperationException($"Missing configuration value '{NewsApiOptions.SectionName}:BaseUrl' in appsettings.");
}

builder.Services.AddHttpClient<INewsFeed, TheNewsApiClient>(client =>
{
    client.BaseAddress = new Uri(newsApiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddRazorPages();

var app = builder.Build();

SeedDatabase(app);

//Seed Data
void SeedDatabase(IHost app)
{
    var scopedFactory = app.Services.GetService<IServiceScopeFactory>();

    using (var scope = scopedFactory.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            SeedData.Seed(services);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred seeding the DB.");
        }
    }
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.MapRazorPages();

app.Run();