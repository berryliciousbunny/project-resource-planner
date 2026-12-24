using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Planner.Web;

public class ProviderService(IHttpClientFactory clients)
{
    public async Task<string> Refresh(Resource resource)
    {
        string url;
        string? token;
        var location = resource.Location.Trim();
        switch (resource.Kind)
        {
            case "Notion":
                var pageId = FindId(location, @"[a-fA-F0-9]{32}|[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}");
                url = "https://api.notion.com/v1/pages/" + pageId;
                token = Environment.GetEnvironmentVariable("PLANNER_NOTION_TOKEN");
                break;
            case "Gmail":
                var threadId = FindId(location, @"[a-fA-F0-9]{10,32}");
                url = "https://gmail.googleapis.com/gmail/v1/users/me/threads/" + threadId + "?format=metadata&metadataHeaders=Subject";
                token = Environment.GetEnvironmentVariable("PLANNER_GOOGLE_TOKEN");
                break;
            case "Drive":
                var fileId = location.Contains("/d/") ? FindId(location, @"(?<=/d/)[A-Za-z0-9_-]+") :
                    location.Contains("id=") ? FindId(location, @"(?<=id=)[A-Za-z0-9_-]+") :
                    location.Contains("/folders/") ? FindId(location, @"(?<=/folders/)[A-Za-z0-9_-]+") : location;
                if (!Regex.IsMatch(fileId, @"^[A-Za-z0-9_-]+$")) throw new ArgumentException("Enter a Drive file ID or link.");
                url = "https://www.googleapis.com/drive/v3/files/" + fileId + "?fields=id,name,mimeType,modifiedTime,webViewLink&supportsAllDrives=true";
                token = Environment.GetEnvironmentVariable("PLANNER_GOOGLE_TOKEN");
                break;
            case "GitHub":
                var repo = Repository(location);
                url = "https://api.github.com/repos/" + repo + "/commits?per_page=1";
                token = Environment.GetEnvironmentVariable("PLANNER_GITHUB_TOKEN");
                break;
            default: throw new ArgumentException("Choose a supported provider resource.");
        }
        if (string.IsNullOrWhiteSpace(token) && resource.Kind != "GitHub")
            throw new InvalidOperationException("The provider access token is not configured for this application process.");
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.UserAgent.ParseAdd("ProjectResourcePlanner/1.0");
        if (!string.IsNullOrWhiteSpace(token)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (resource.Kind == "Notion") request.Headers.Add("Notion-Version", "2025-09-03");
        using var client = clients.CreateClient();
        using var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Provider returned {(int)response.StatusCode}. Check the linked item and connection.");
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        return resource.Kind switch
        {
            "Drive" => StringProperty(root, "name") + " · " + StringProperty(root, "modifiedTime"),
            "Gmail" => GmailSubject(root),
            "Notion" => NotionTitle(root),
            "GitHub" => GitHubCommit(root),
            _ => ""
        };
    }
    static string FindId(string input, string pattern)
    {
        var match = Regex.Match(input, pattern);
        if (!match.Success) throw new ArgumentException("The link does not contain a recognized item ID.");
        return match.Value;
    }
    static string Repository(string input)
    {
        var path = Uri.TryCreate(input, UriKind.Absolute, out var uri) && uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase)
            ? uri.AbsolutePath.Trim('/') : input.Trim('/');
        path = Regex.Replace(path, @"\.git$", "");
        if (!Regex.IsMatch(path, @"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$"))
            throw new ArgumentException("Enter a GitHub repository URL or owner/repository.");
        return path;
    }
    static string StringProperty(JsonElement e, string key) =>
        e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() ?? "" : "";
    static string GmailSubject(JsonElement root)
    {
        if (!root.TryGetProperty("messages", out var messages)) return "Thread";
        foreach (var message in messages.EnumerateArray())
            if (message.TryGetProperty("payload", out var payload) && payload.TryGetProperty("headers", out var headers))
                foreach (var h in headers.EnumerateArray())
                    if (StringProperty(h, "name").Equals("Subject", StringComparison.OrdinalIgnoreCase)) return StringProperty(h, "value");
        return "Thread";
    }
    static string NotionTitle(JsonElement root)
    {
        if (root.TryGetProperty("properties", out var props))
            foreach (var prop in props.EnumerateObject())
                if (prop.Value.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.Array)
                    return string.Concat(title.EnumerateArray().Select(t => StringProperty(t, "plain_text")));
        return "Notion page";
    }
    static string GitHubCommit(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0) return "No commits";
        var first = root[0];
        return first.TryGetProperty("commit", out var commit) ? StringProperty(commit, "message").Split('\n')[0] : "Latest commit";
    }
}
