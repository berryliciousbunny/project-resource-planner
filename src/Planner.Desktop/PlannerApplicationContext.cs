using Planner.Web;

namespace Planner.Desktop;

internal sealed class PlannerApplicationContext : ApplicationContext
{
    readonly PlannerWindow window;
    readonly NotifyIcon tray;
    readonly ContextMenuStrip menu = new();
    readonly DesktopNotes notes;
    bool exiting;
    bool cleaned;

    public PlannerApplicationContext(IServiceProvider services, PlannerService store)
    {
        window = new PlannerWindow(services);
        notes = new DesktopNotes(store);
        menu.Items.Add("Open planner", null, (_, _) => ShowPlanner());
        menu.Items.Add("New sticky note", null, (_, _) => notes.AddNew());
        menu.Items.Add("Exit planner", null, (_, _) => ExitPlanner());
        tray = new NotifyIcon { Icon = AppIcon.Load(SystemInformation.SmallIconSize), Text = "Project Resource Planner", ContextMenuStrip = menu, Visible = true };
        tray.DoubleClick += (_, _) => ShowPlanner();
        window.FormClosing += (_, e) =>
        {
            if (!exiting && e.CloseReason == CloseReason.UserClosing && store.List<StickyNote>().Any(n => n.DesktopVisible && !n.Archived))
            {
                e.Cancel = true;
                window.Hide();
                tray.ShowBalloonTip(2500, "Planner is running", "Desktop notes remain available. Use the tray icon to reopen or exit.", ToolTipIcon.Info);
            }
        };
        window.FormClosed += (_, _) => ExitThread();
        notes.Start();
        window.Show();
    }

    void ShowPlanner()
    {
        window.Show();
        if (window.WindowState == FormWindowState.Minimized) window.WindowState = FormWindowState.Normal;
        window.Activate();
    }

    void ExitPlanner()
    {
        exiting = true;
        window.Close();
    }

    protected override void ExitThreadCore()
    {
        if (!cleaned)
        {
            cleaned = true;
            notes.Dispose();
            tray.Visible = false;
            tray.Dispose();
            menu.Dispose();
        }
        base.ExitThreadCore();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !cleaned) ExitThreadCore();
        base.Dispose(disposing);
    }
}

