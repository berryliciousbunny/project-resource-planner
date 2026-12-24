using Microsoft.Extensions.DependencyInjection;
using Planner.Web;

namespace Planner.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddWindowsFormsBlazorWebView();
        PlannerServices.Register(services, desktopNotes: true);
        services.AddScoped<IBackupExport, DesktopBackupExport>();
        using var provider = services.BuildServiceProvider();
        try
        {
            PlannerServices.Initialize(provider);
            var reminders = provider.GetRequiredService<ReminderWorker>();
            reminders.StartAsync(CancellationToken.None).GetAwaiter().GetResult();
            try
            {
                using var context = new PlannerApplicationContext(provider, provider.GetRequiredService<PlannerService>());
                Application.Run(context);
            }
            finally { reminders.StopAsync(CancellationToken.None).GetAwaiter().GetResult(); }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Resource Planner could not start", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
