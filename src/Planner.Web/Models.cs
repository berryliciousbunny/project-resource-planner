using Microsoft.EntityFrameworkCore;

namespace Planner.Web;

public record PlannerPaths(string DataDirectory)
{
    public string Database => Path.Combine(DataDirectory, "planner.db");
}
public record DesktopNotesOptions(bool Available);
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Tags { get; set; } = "";
    public int? CategoryId { get; set; }
    public string Status { get; set; } = "Planning";
    public string Priority { get; set; } = "Medium";
    public DateOnly? DueDate { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
public class WorkTask
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = "";
    public string Status { get; set; } = "To do";
    public DateOnly? DueDate { get; set; }
    public DateOnly? CompletedDate { get; set; }
    public bool IsMilestone { get; set; }
}
public class Resource
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Label { get; set; } = "";
    public string Kind { get; set; } = "Web link";
    public string Location { get; set; } = "";
    public bool Pinned { get; set; }
    public string Metadata { get; set; } = "";
    public DateTime? RefreshedAt { get; set; }
}
public class Recap
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Accomplishments { get; set; } = "";
    public string Blockers { get; set; } = "";
    public string Decisions { get; set; } = "";
    public string NextActions { get; set; } = "";
}
public class Activity
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Summary { get; set; } = "";
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
public class StickyNote
{
    public int Id { get; set; }
    public int? ProjectId { get; set; }
    public string Text { get; set; } = "";
    public string Color { get; set; } = "Amber";
    public bool Pinned { get; set; }
    public bool Archived { get; set; }
    public bool DesktopVisible { get; set; }
    public bool DesktopTopMost { get; set; } = true;
    public int? DesktopX { get; set; }
    public int? DesktopY { get; set; }
}
public class CalendarEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public int? ProjectId { get; set; }
}
public class Reminder
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public DateTime DueUtc { get; set; }
    public DateTime? SnoozedUntil { get; set; }
    public bool Dismissed { get; set; }
}
public class TimeBlock
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Color { get; set; } = "Lavender";
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public int? ProjectId { get; set; }
    public int? TaskId { get; set; }
}
public class Verse
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public string Reference { get; set; } = "";
    public string Translation { get; set; } = "";
    public bool Archived { get; set; }
}
public class Affirmation
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public bool Archived { get; set; }
}
public class Quote
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public string Attribution { get; set; } = "";
    public bool Archived { get; set; }
}
public class DailySelection
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int? VerseId { get; set; }
    public int? AffirmationId { get; set; }
}
public class FocusSession
{
    public int Id { get; set; }
    public int QuoteId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }
}
public class Preference
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public string Value { get; set; } = "";
}
public class PlannerDb(DbContextOptions<PlannerDb> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<WorkTask> Tasks => Set<WorkTask>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<Recap> Recaps => Set<Recap>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<StickyNote> Notes => Set<StickyNote>();
    public DbSet<CalendarEvent> Events => Set<CalendarEvent>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<TimeBlock> Blocks => Set<TimeBlock>();
    public DbSet<Verse> Verses => Set<Verse>();
    public DbSet<Affirmation> Affirmations => Set<Affirmation>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<DailySelection> Selections => Set<DailySelection>();
    public DbSet<FocusSession> Sessions => Set<FocusSession>();
    public DbSet<Preference> Preferences => Set<Preference>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<DailySelection>().HasIndex(x => x.Date).IsUnique();
        model.Entity<Preference>().HasIndex(x => x.Key).IsUnique();
        model.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        model.Entity<WorkTask>().HasOne<Project>().WithMany().HasForeignKey(x => x.ProjectId);
        model.Entity<Resource>().HasOne<Project>().WithMany().HasForeignKey(x => x.ProjectId);
        model.Entity<Recap>().HasOne<Project>().WithMany().HasForeignKey(x => x.ProjectId);
        model.Entity<Activity>().HasOne<Project>().WithMany().HasForeignKey(x => x.ProjectId);
        model.Entity<Project>().HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId);
        model.Entity<Reminder>().HasOne<CalendarEvent>().WithMany().HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
    }
}
