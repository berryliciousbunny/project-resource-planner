using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace Planner.Web;

public static class PlannerServices
{
    public static void Register(IServiceCollection services, bool desktopNotes = false)
    {
        var dataDir = Environment.GetEnvironmentVariable("PLANNER_DATA_DIR")
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ProjectResourcePlanner");
        Directory.CreateDirectory(dataDir);
        services.AddSingleton(new PlannerPaths(dataDir));
        services.AddSingleton(new DesktopNotesOptions(desktopNotes));
        services.AddDbContextFactory<PlannerDb>(options =>
            options.UseSqlite($"Data Source={Path.Combine(dataDir, "planner.db")}"));
        services.AddSingleton<PlannerService>();
        services.AddSingleton<ResourceOpener>();
        services.AddSingleton<ReminderWorker>();
        services.AddHttpClient();
        services.AddSingleton<ProviderService>();
        services.AddSingleton<GitService>();
        services.AddScoped<IBackupExport, WebBackupExport>();
    }
    public static void Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<PlannerDb>>();
        using var db = factory.CreateDbContext();
        db.Database.Migrate();
    }
}

public interface IBackupExport
{
    Task ExportAsync();
}

public class WebBackupExport(NavigationManager navigation) : IBackupExport
{
    public Task ExportAsync()
    {
        navigation.NavigateTo("/backup", forceLoad: true);
        return Task.CompletedTask;
    }
}
