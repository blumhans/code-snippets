using Data;
using Data.Decorators;
using Microsoft.Extensions.Caching.Memory;
using WithDecoratorWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddScoped<IHomeContentService, HomeContentService>();
//builder.Services.AddScoped<IDataProvider, DataProvider>();

builder.Services.AddScoped<IDataProvider>(
                x =>
                    new DataProviderCacheDecorator(
                                                    new DataProvider(),
                                                    x.GetService<IMemoryCache>()!
                                                    )
                );

//builder.Services.AddScoped<IDataProvider>(
//                x =>
//                    new DataProviderTimingDecorator(
//                        new DataProviderCacheDecorator(
//                                                        new DataProvider(),
//                                                        x.GetService<IMemoryCache>()!
//                                                        )
//                        )
//                );


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
