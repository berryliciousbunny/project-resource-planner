using System.Diagnostics;

namespace Planner.Web;

public class ResourceOpener
{
    public void Open(string location, string kind)
    {
        if (kind is "Local file" or "Local folder" or "Repository")
        {
            if (!Path.IsPathFullyQualified(location) || (!File.Exists(location) && !Directory.Exists(location)))
                throw new ArgumentException("The local resource does not exist at this path.");
        }
        else if (!Uri.TryCreate(location, UriKind.Absolute, out var uri) || uri.Scheme is not ("https" or "http"))
            throw new ArgumentException("Enter an HTTP or HTTPS link.");
        Process.Start(new ProcessStartInfo(location) { UseShellExecute = true });
    }
}
