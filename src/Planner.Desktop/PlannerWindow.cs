using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Planner.Web.Components;

namespace Planner.Desktop;

public class PlannerWindow : Form
{
    public PlannerWindow(IServiceProvider services)
    {
        Text = "Project Resource Planner";
        Icon = AppIcon.Load();
        ClientSize = new Size(1280, 850);
        MinimumSize = new Size(800, 550);
        StartPosition = FormStartPosition.CenterScreen;

        var view = new BlazorWebView
        {
            Dock = DockStyle.Fill,
            HostPage = "wwwroot/index.html",
            Services = services
        };
        view.RootComponents.Add<HybridRoot>("#app");
        view.RootComponents.Add<HeadOutlet>("head::after");
        Controls.Add(view);
    }
}
