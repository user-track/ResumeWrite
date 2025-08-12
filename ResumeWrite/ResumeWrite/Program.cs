using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using ResumeWrite.Client.Data;
using ResumeWrite.Client.Pages;
using ResumeWrite.Components;

var builder = WebApplication.CreateBuilder(args);
string ConnectionString = "Server=DESKTOP-RMOAE22;Initial Catalog=ResumeScr;User ID=sa;Password=sa1234;TrustServerCertificate=True";

builder.Services.AddDbContext<ResumeContext>(options =>
{
    options.UseSqlServer(ConnectionString);
});

// Add MudBlazor services
builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();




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


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(ResumeWrite.Client._Imports).Assembly);

app.Run();
