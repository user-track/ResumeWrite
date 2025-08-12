using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using ResumeWrite.Client.Data;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ResumeDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

builder.Services.AddDbContext<ResumeContext>(options =>
{
    options.UseSqlServer(ConnectionString);
});
builder.Services.AddMudServices();

await builder.Build().RunAsync();
