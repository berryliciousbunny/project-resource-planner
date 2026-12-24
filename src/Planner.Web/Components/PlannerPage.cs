using Microsoft.AspNetCore.Components;

namespace Planner.Web.Components;

public class PlannerPage : ComponentBase
{
    protected string? Error;
    protected string? Notice;
    protected void Run(Action action)
    {
        Error = null; Notice = null;
        try { action(); }
        catch (Exception ex) { Error = ex.Message; }
    }
    protected async Task RunAsync(Func<Task> action)
    {
        Error = null; Notice = null;
        try { await action(); }
        catch (Exception ex) { Error = ex.Message; }
    }
    public static string Friendly(DateOnly date)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return (date.DayNumber - today.DayNumber) switch
        {
            0 => "today",
            1 => "tomorrow",
            -1 => "yesterday",
            _ => date.ToString(date.Year == today.Year ? "ddd, MMM d" : "MMM d, yyyy")
        };
    }
    protected static string Local(DateTime utc) => utc.ToLocalTime().ToString("g");
    protected static DateTime ToUtc(DateTime local)
    {
        var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        if (TimeZoneInfo.Local.IsInvalidTime(unspecified) || TimeZoneInfo.Local.IsAmbiguousTime(unspecified))
            throw new ArgumentException("This local time is ambiguous or unavailable. Select a different time.");
        return TimeZoneInfo.ConvertTimeToUtc(unspecified);
    }
}
