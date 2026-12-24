using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Planner.Web;

public class PlannerService(IDbContextFactory<PlannerDb> factory, PlannerPaths paths)
{
    private readonly object gate = new();
    public List<T> List<T>() where T : class
    {
        lock (gate)
        {
            using var db = factory.CreateDbContext();
            return db.Set<T>().AsNoTracking().ToList();
        }
    }
    public void Save<T>(T item, string? activity = null) where T : class
    {
        lock (gate)
        {
            using var db = factory.CreateDbContext();
            var entry = db.Entry(item);
            var id = (int)entry.Property("Id").CurrentValue!;
            Validate(item, db);
            if (item is Project project) project.UpdatedAt = DateTime.UtcNow;
            if (item is WorkTask task)
                task.CompletedDate = task.Status == "Done"
                    ? task.CompletedDate ?? DateOnly.FromDateTime(DateTime.Today)
                    : null;
            if (id == 0) db.Add(item); else db.Update(item);
            if (activity is not null)
            {
                int? projectId = item switch
                {
                    Project p when p.Id != 0 => p.Id,
                    WorkTask t => t.ProjectId, Resource r => r.ProjectId,
                    Recap r => r.ProjectId, _ => null
                };
                if (projectId is int pid)
                {
                    var p = db.Projects.Find(pid);
                    if (p != null) p.UpdatedAt = DateTime.UtcNow;
                    db.Activities.Add(new Activity { ProjectId = pid, Summary = activity });
                }
            }
            db.SaveChanges();
        }
    }
    private static void Validate<T>(T item, PlannerDb db) where T : class
    {
        static void Required(string? value, string name)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException(name + " is required.");
        }
        switch (item)
        {
            case Project p: Required(p.Name, "Project name"); break;
            case Category c: Required(c.Name, "Category name"); c.Name = c.Name.Trim(); break;
            case WorkTask t: Required(t.Title, "Task title"); break;
            case Resource r:
                Required(r.Label, "Resource label"); Required(r.Location, "Location"); break;
            case StickyNote n: Required(n.Text, "Note"); break;
            case CalendarEvent e:
                Required(e.Title, "Event title");
                if (e.EndUtc <= e.StartUtc) throw new ArgumentException("End must follow start.");
                break;
            case TimeBlock b:
                Required(b.Title, "Block title");
                if (b.EndUtc <= b.StartUtc) throw new ArgumentException("End must follow start.");
                if (b.TaskId is int taskId)
                {
                    var task = db.Tasks.Find(taskId) ?? throw new ArgumentException("The selected task no longer exists.");
                    if (b.ProjectId != task.ProjectId) throw new ArgumentException("The task must belong to the selected project.");
                }
                break;
            case Verse v: Required(v.Text, "Verse"); Required(v.Reference, "Reference"); Required(v.Translation, "Translation"); break;
            case Affirmation a: Required(a.Text, "Affirmation"); break;
            case Quote q: Required(q.Text, "Quote"); break;
        }
    }
    public void Delete<T>(int id) where T : class
    {
        lock (gate)
        {
            using var db = factory.CreateDbContext();
            var item = db.Set<T>().Find(id);
            if (item != null)
            {
                if (item is WorkTask)
                    foreach (var block in db.Blocks.Where(b => b.TaskId == id)) block.TaskId = null;
                db.Remove(item);
                db.SaveChanges();
            }
        }
    }
    public void SaveEvent(CalendarEvent item, DateTime? reminderUtc)
    {
        lock (gate)
        {
            Save(item);
            using var db = factory.CreateDbContext();
            var reminder = db.Reminders.SingleOrDefault(r => r.EventId == item.Id);
            if (reminderUtc is null)
            {
                if (reminder != null) db.Remove(reminder);
            }
            else if (reminder == null)
                db.Reminders.Add(new Reminder { EventId = item.Id, DueUtc = reminderUtc.Value });
            else
            {
                reminder.DueUtc = reminderUtc.Value;
                reminder.SnoozedUntil = null;
                reminder.Dismissed = false;
            }
            db.SaveChanges();
        }
    }
    public void SetTheme(string theme)
    {
        lock (gate)
        {
            using var db = factory.CreateDbContext();
            var pref = db.Preferences.SingleOrDefault(p => p.Key == "theme");
            if (pref == null) db.Preferences.Add(new Preference { Key = "theme", Value = theme });
            else pref.Value = theme;
            db.SaveChanges();
        }
    }
    public DailySelection Today() => SelectionFor(DateOnly.FromDateTime(DateTime.Today));
    public DailySelection SelectionFor(DateOnly date)
    {
        lock (gate)
        {
            using var db = factory.CreateDbContext();
            var selection = db.Selections.SingleOrDefault(s => s.Date == date);
            if (selection != null)
            {
                if (selection.VerseId is null && RandomVerse(db) is int verseId)
                {
                    selection.VerseId = verseId;
                    db.SaveChanges();
                }
                return selection;
            }
            var affirmations = db.Affirmations.Where(a => !a.Archived).OrderBy(a => a.Id).Select(a => a.Id).ToList();
            selection = new DailySelection
            {
                Date = date,
                VerseId = RandomVerse(db),
                AffirmationId = affirmations.Count == 0 ? null : affirmations[date.DayNumber % affirmations.Count]
            };
            db.Selections.Add(selection);
            db.SaveChanges();
            return selection;
        }
    }
    // Skips recently shown verses, so none repeats until at least half the library has had a turn.
    private static int? RandomVerse(PlannerDb db)
    {
        var verses = db.Verses.Where(v => !v.Archived).Select(v => v.Id).ToList();
        if (verses.Count == 0) return null;
        var recent = db.Selections.Where(s => s.VerseId != null).OrderByDescending(s => s.Date)
            .Take(verses.Count / 2).Select(s => s.VerseId!.Value).ToHashSet();
        var choices = verses.Where(id => !recent.Contains(id)).ToList();
        return choices[Random.Shared.Next(choices.Count)];
    }
    public byte[] Backup()
    {
        lock (gate)
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
            try
            {
                using (var source = new SqliteConnection($"Data Source={paths.Database};Pooling=False"))
                using (var target = new SqliteConnection($"Data Source={temp};Pooling=False"))
                {
                    source.Open(); target.Open(); source.BackupDatabase(target);
                }
                return File.ReadAllBytes(temp);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
    public void Restore(byte[] bytes)
    {
        lock (gate)
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
            try
            {
                File.WriteAllBytes(temp, bytes);
                using var source = new SqliteConnection($"Data Source={temp};Mode=ReadOnly;Pooling=False");
                source.Open();
                using var check = source.CreateCommand();
                check.CommandText = "PRAGMA integrity_check";
                if ((string?)check.ExecuteScalar() != "ok") throw new ArgumentException("Invalid database.");
                check.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name IN ('Projects','Tasks','Resources','Recaps','Notes','Events','Reminders','Blocks','Verses','Affirmations','Quotes','Selections','Sessions','Preferences','Categories','Activities')";
                if (Convert.ToInt32(check.ExecuteScalar()) != 16) throw new ArgumentException("Not a compatible planner backup.");
                using (var target = new SqliteConnection($"Data Source={paths.Database};Pooling=False"))
                {
                    target.Open(); source.BackupDatabase(target);
                }
                using var db = factory.CreateDbContext();
                db.Database.Migrate();
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
}

public class ReminderWorker(PlannerService planner) : BackgroundService
{
    public event Action? Changed;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                if (planner.List<Reminder>().Any(r => !r.Dismissed &&
                    (r.SnoozedUntil ?? r.DueUtc) <= DateTime.UtcNow))
                    Changed?.Invoke();
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
    }
}
