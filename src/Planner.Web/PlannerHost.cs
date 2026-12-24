using Microsoft.EntityFrameworkCore;
using Planner.Web.Components;

namespace Planner.Web;

public static class PlannerHost
{
    public static WebApplication Build(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.WebHost.UseUrls("http://localhost:5180");
        PlannerServices.Register(builder.Services);
        builder.Services.AddHostedService(sp => sp.GetRequiredService<ReminderWorker>());
        builder.Services.AddRazorComponents().AddInteractiveServerComponents();
        var app = builder.Build();
        PlannerServices.Initialize(app.Services);
        app.UseStaticFiles();
        app.UseAntiforgery();
        app.MapGet("/backup", (PlannerService store) => Results.File(store.Backup(), "application/octet-stream", "planner-backup.db"));
        app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
        return app;
    }
}
