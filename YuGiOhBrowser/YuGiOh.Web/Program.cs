using YugiOH.Application.Interfaces;
using YugiOH.Infrastructure.Http;
using YugiOH.Infrastructure.Repositories;
using YuGiOh.Application.Services;
using YuGiOh.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// HttpClient para YgoApiClient
builder.Services.AddHttpClient<YgoApiClient>(client =>
{
    client.BaseAddress = new Uri("https://db.ygoprodeck.com/api/v7/");
});

// Inyección de dependencias
/*
AddSingleton
*/
builder.Services.AddScoped<ICardRepository, CardRepository>();
builder.Services.AddScoped<ICardService, CardService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();