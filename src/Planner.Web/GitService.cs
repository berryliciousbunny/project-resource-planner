using System.Diagnostics;

namespace Planner.Web;

public record PushPreview(string Path, string Remote, string Branch, string Destination, string Commits);

public class GitService
{
    async Task<string> Run(string path, params string[] args)
    {
        if (!Path.IsPathFullyQualified(path) || !Directory.Exists(path))
            throw new ArgumentException("Choose an existing local repository folder.");
        var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        start.ArgumentList.Add("-C"); start.ArgumentList.Add(path);
        foreach (var arg in args) start.ArgumentList.Add(arg);
        using var process = Process.Start(start) ?? throw new InvalidOperationException("Git could not be started.");
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException) { process.Kill(true); throw new InvalidOperationException("Git operation timed out."); }
        var stdout = await output;
        var stderr = await error;
        if (process.ExitCode != 0) throw new InvalidOperationException(string.IsNullOrWhiteSpace(stderr) ? "Git operation failed." : stderr.Trim());
        return stdout.Trim();
    }
    public async Task<PushPreview> Preview(string path)
    {
        var branch = await Run(path, "branch", "--show-current");
        if (string.IsNullOrWhiteSpace(branch)) throw new InvalidOperationException("The repository has no current branch.");
        var remote = await Run(path, "config", "--get", $"branch.{branch}.remote");
        var destination = await Run(path, "config", "--get", $"branch.{branch}.merge");
        if (remote == "." || !destination.StartsWith("refs/heads/", StringComparison.Ordinal))
            throw new InvalidOperationException("Configure an upstream remote branch in Git first.");
        var commits = await Run(path, "log", "--oneline", "@{upstream}..HEAD");
        return new PushPreview(path, remote, branch, destination, commits);
    }
    public async Task<string> Push(PushPreview confirmed)
    {
        var current = await Preview(confirmed.Path);
        if (current != confirmed) throw new InvalidOperationException("Repository state changed. Preview again.");
        if (string.IsNullOrWhiteSpace(current.Commits)) throw new InvalidOperationException("No pending commits.");
        await Run(current.Path, "push", current.Remote, $"HEAD:{current.Destination}");
        return "Push completed.";
    }
}
