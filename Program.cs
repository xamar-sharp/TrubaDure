using TrubaDure.Queries;
using TrubaDure.Commands;
using Microsoft.EntityFrameworkCore;
using TrubaDure.Services;
using Microsoft.AspNetCore.StaticFiles;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var connectionString = builder.Configuration.GetConnectionString("TrubaDb");
builder.Services.AddSqlServer<TrubaDBRepository>(connectionString, null, null);
builder.Services.AddScoped<GetLastFiveSongsQuery>();
builder.Services.AddScoped<GetLastFiveVideosQuery>();
builder.Services.AddScoped<GetSongsByPatternQuery>();
builder.Services.AddScoped<GetVideosByPatternQuery>();
builder.Services.AddScoped<DeleteSongCommand>();
builder.Services.AddScoped<DeleteVideoCommand>();
builder.Services.AddScoped<CreateSongCommand>();
builder.Services.AddScoped<CreateVideoCommand>();
var app = builder.Build();
app.UseRouting();
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".mp4"] = "video/mp4";
provider.Mappings[".mp3"] = "audio/mpeg";
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider,
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers["Accept-Ranges"] = "bytes";
        ctx.Context.Response.Headers["Cache-Control"] = "no-cache, no-store";
        ctx.Context.Response.Headers["Pragma"] = "no-cache";
        ctx.Context.Response.Headers["Expires"] = "0";
    }
});
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();