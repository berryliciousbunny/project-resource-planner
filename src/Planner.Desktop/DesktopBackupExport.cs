using Planner.Web;

namespace Planner.Desktop;

public class DesktopBackupExport(PlannerService store) : IBackupExport
{
    public Task ExportAsync()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Save planner backup",
            Filter = "Planner database (*.db)|*.db",
            FileName = $"planner-backup-{DateTime.Today:yyyy-MM-dd}.db",
            AddExtension = true,
            DefaultExt = "db"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
            File.WriteAllBytes(dialog.FileName, store.Backup());
        return Task.CompletedTask;
    }
}
