using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.AspNetCore.Components;
using Planner.Web;
using Xunit;

namespace Planner.Tests;

public class PlannerServiceTests : IDisposable
{
    [Fact]
    public void LibrarySectionsHaveDistinctRouteComponents()
    {
        var routes = new (Type Page, string Route)[]
        {
            (typeof(Planner.Web.Components.Pages.Tasks), "/tasks"),
            (typeof(Planner.Web.Components.Pages.Resources), "/resources"),
            (typeof(Planner.Web.Components.Pages.Recaps), "/recaps"),
            (typeof(Planner.Web.Components.Pages.ProjectTasks), "/projects/{Id:int}/tasks"),
            (typeof(Planner.Web.Components.Pages.ProjectResources), "/projects/{Id:int}/resources"),
            (typeof(Planner.Web.Components.Pages.ProjectRecaps), "/projects/{Id:int}/recaps")
        };
        Assert.Equal(routes.Length, routes.Select(r => r.Page).Distinct().Count());
        foreach (var (page, route) in routes)
            Assert.Contains(page.GetCustomAttributes(typeof(RouteAttribute), false).Cast<RouteAttribute>(),
                attribute => attribute.Template == route);
    }
    readonly string directory = Path.Combine(Path.GetTempPath(), "planner-test-" + Guid.NewGuid());
    readonly PlannerService store;
    readonly PooledDbContextFactory<PlannerDb> factory;
    public PlannerServiceTests()
    {
        Directory.CreateDirectory(directory);
        var options = new DbContextOptionsBuilder<PlannerDb>()
            .UseSqlite($"Data Source={Path.Combine(directory, "planner.db")};Pooling=False").Options;
        factory = new(options);
        using var db = factory.CreateDbContext();
        db.Database.Migrate();
        store = new(factory, new PlannerPaths(directory));
    }
    [Fact]
    public void ProjectTaskAndRecapPersist()
    {
        var project = new Project { Name = "Test project", Status = "Active" };
        store.Save(project);
        store.Save(new WorkTask { ProjectId = project.Id, Title = "First task", Status = "Done" }, "Task completed");
        store.Save(new Recap { ProjectId = project.Id, NextActions = "Review" }, "Recap saved");
        Assert.Single(store.List<Project>());
        Assert.Equal("Done", Assert.Single(store.List<WorkTask>()).Status);
        Assert.Equal("Review", Assert.Single(store.List<Recap>()).NextActions);
        Assert.Equal(2, store.List<Activity>().Count);
    }
    [Fact]
    public void RejectsInvalidEntries()
    {
        Assert.Throws<ArgumentException>(() => store.Save(new Project()));
        Assert.Throws<ArgumentException>(() => store.Save(new TimeBlock
        {
            Title = "Invalid", StartUtc = DateTime.UtcNow, EndUtc = DateTime.UtcNow.AddHours(-1)
        }));
    }
    [Fact]
    public void DailySelectionIsStable()
    {
        var verse = new Verse { Text = "Example verse", Reference = "Reference", Translation = "Example" };
        store.Save(verse);
        var first = store.Today();
        var second = store.Today();
        Assert.Equal(first.Id, second.Id);
        Assert.Equal(verse.Id, first.VerseId);
    }
    [Fact]
    public void DailyVerseIsRandomWithoutRecentRepeats()
    {
        for (var i = 1; i <= 20; i++)
            store.Save(new Verse { Text = "Verse " + i, Reference = "Reference " + i, Translation = "Example", Archived = i == 20 });
        var archived = store.List<Verse>().Single(v => v.Archived).Id;
        var start = new DateOnly(2027, 1, 1);
        var shown = Enumerable.Range(0, 60).Select(day => store.SelectionFor(start.AddDays(day)).VerseId!.Value).ToList();
        Assert.Equal(shown, Enumerable.Range(0, 60).Select(day => store.SelectionFor(start.AddDays(day)).VerseId!.Value));
        Assert.DoesNotContain(archived, shown);
        for (var day = 0; day < shown.Count; day++)
            Assert.DoesNotContain(shown[day], shown.Skip(day + 1).Take(9));
        Assert.Contains(Enumerable.Range(1, 59), day => shown[day] != shown[day - 1] % 19 + 1);
    }
    [Fact]
    public void DailyVerseIsPickedOnceLibraryHasVerses()
    {
        Assert.Null(store.Today().VerseId);
        var verse = new Verse { Text = "Example verse", Reference = "Reference", Translation = "Example" };
        store.Save(verse);
        Assert.Equal(verse.Id, store.Today().VerseId);
    }
    [Fact]
    public void ReminderCanBeUpdatedAndDismissed()
    {
        var now = DateTime.UtcNow;
        var item = new CalendarEvent { Title = "Meeting", StartUtc = now, EndUtc = now.AddHours(1) };
        store.SaveEvent(item, now.AddMinutes(-10));
        var reminder = Assert.Single(store.List<Reminder>());
        reminder.Dismissed = true;
        store.Save(reminder);
        Assert.True(Assert.Single(store.List<Reminder>()).Dismissed);
        store.Delete<CalendarEvent>(item.Id);
        Assert.Empty(store.List<Reminder>());
    }
    [Fact]
    public void BackupRestoresEarlierData()
    {
        store.Save(new Project { Name = "Original" });
        var backup = store.Backup();
        store.Save(new Project { Name = "Later" });
        store.Restore(backup);
        Assert.Equal("Original", Assert.Single(store.List<Project>()).Name);
    }
    [Fact]
    public void TimeBlockStoresDetailsAndLinksToProjectTask()
    {
        var project = new Project { Name = "Project" };
        store.Save(project);
        var task = new WorkTask { ProjectId = project.Id, Title = "Write draft" };
        store.Save(task);
        var block = new TimeBlock
        {
            Title = task.Title, Description = "Draft the introduction", Color = "Mint",
            ProjectId = project.Id, TaskId = task.Id,
            StartUtc = DateTime.UtcNow, EndUtc = DateTime.UtcNow.AddHours(1)
        };
        store.Save(block);
        var saved = Assert.Single(store.List<TimeBlock>());
        Assert.Equal("Mint", saved.Color);
        Assert.Equal("Draft the introduction", saved.Description);
        Assert.Equal(task.Id, saved.TaskId);
        saved.ProjectId = null;
        Assert.Throws<ArgumentException>(() => store.Save(saved));
    }
    [Fact]
    public void TaskCompletionTracksDateAndReopeningClearsIt()
    {
        var project = new Project { Name = "Project" };
        store.Save(project);
        var task = new WorkTask { ProjectId = project.Id, Title = "Draft", Status = "Done" };
        store.Save(task);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today), Assert.Single(store.List<WorkTask>()).CompletedDate);
        task.Status = "To do";
        store.Save(task);
        Assert.Null(Assert.Single(store.List<WorkTask>()).CompletedDate);
        task.Status = "Done";
        task.CompletedDate = new DateOnly(2025, 1, 2);
        store.Save(task);
        Assert.Equal(new DateOnly(2025, 1, 2), Assert.Single(store.List<WorkTask>()).CompletedDate);
    }
    [Fact]
    public void RemovingTaskPreservesLinkedTimeBlock()
    {
        var project = new Project { Name = "Project" };
        store.Save(project);
        var task = new WorkTask { ProjectId = project.Id, Title = "Draft" };
        store.Save(task);
        store.Save(new TimeBlock { Title = "Draft", ProjectId = project.Id, TaskId = task.Id,
            StartUtc = DateTime.UtcNow, EndUtc = DateTime.UtcNow.AddHours(1) });
        store.Delete<WorkTask>(task.Id);
        var block = Assert.Single(store.List<TimeBlock>());
        Assert.Null(block.TaskId);
        Assert.Equal(project.Id, block.ProjectId);
    }
    [Fact]
    public void DesktopNotePreferencesPersist()
    {
        store.Save(new StickyNote { Text = "Desktop note", DesktopVisible = true, DesktopTopMost = false, DesktopX = 30, DesktopY = 50 });
        var note = Assert.Single(store.List<StickyNote>());
        Assert.True(note.DesktopVisible);
        Assert.False(note.DesktopTopMost);
        Assert.Equal(30, note.DesktopX);
        Assert.Equal(50, note.DesktopY);
    }
    [Fact]
    public void ExistingTimeBlocksUpgradeWithPastelDefaults()
    {
        using var db = factory.CreateDbContext();
        var migrator = db.GetService<IMigrator>();
        migrator.Migrate("20261222054617_InitialPlanner");
        db.Database.ExecuteSqlRaw("""
            INSERT INTO Blocks (Title, StartUtc, EndUtc)
            VALUES ('Existing block', '2026-12-22 09:00:00', '2026-12-22 10:00:00')
            """);
        migrator.Migrate();
        var block = Assert.Single(db.Blocks.AsNoTracking());
        Assert.Equal("Existing block", block.Title);
        Assert.Equal("Lavender", block.Color);
        Assert.Equal("", block.Description);
    }
    [Fact]
    public void RestoringEarlierBackupAppliesCurrentMigrations()
    {
        using (var db = factory.CreateDbContext())
            db.GetService<IMigrator>().Migrate("20261222054617_InitialPlanner");
        var backup = store.Backup();
        using (var db = factory.CreateDbContext())
            db.Database.Migrate();
        store.Restore(backup);
        store.Save(new TimeBlock
        {
            Title = "Restored schedule", Color = "Rose", Description = "Review",
            StartUtc = DateTime.UtcNow, EndUtc = DateTime.UtcNow.AddHours(1)
        });
        Assert.Equal("Rose", Assert.Single(store.List<TimeBlock>()).Color);
    }
    public void Dispose()
    {
        if (Directory.Exists(directory)) Directory.Delete(directory, true);
    }
}
