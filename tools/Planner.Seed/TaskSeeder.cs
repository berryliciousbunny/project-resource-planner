using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Planner.Web;
using System.Text.Json;

internal static class TaskSeeder
{
    sealed record ProjectSeed(string Project, TaskSeed[] Tasks);
    sealed record TaskSeed(string Title, string Status, DateOnly? CompletedDate);

    public static int Run(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("Usage: Planner.Seed --tasks-preview|--tasks-apply <seed-data-directory>");
            return 1;
        }

        var seeds = JsonSerializer.Deserialize<ProjectSeed[]>(
            File.ReadAllText(Path.Combine(args[1], "tasks.local.json")),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        if (seeds.Length == 0 || seeds.Any(p => string.IsNullOrWhiteSpace(p.Project) ||
            p.Tasks.Any(t => string.IsNullOrWhiteSpace(t.Title) || t.Status is not ("To do" or "Done"))))
            throw new InvalidDataException("Invalid task seed.");

        var directory = Environment.GetEnvironmentVariable("PLANNER_DATA_DIR")
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ProjectResourcePlanner");
        var path = Path.Combine(directory, "planner.db");
        if (!File.Exists(path)) throw new FileNotFoundException("Planner database not found.", path);
        var apply = args[0] == "--tasks-apply";
        SQLitePCL.Batteries_V2.Init();
        using var db = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path, Mode = apply ? SqliteOpenMode.ReadWrite : SqliteOpenMode.ReadOnly, Pooling = false
        }.ToString());
        db.Open();
        using (var setup = db.CreateCommand())
        {
            setup.CommandText = "PRAGMA busy_timeout=10000; PRAGMA foreign_keys=ON;";
            setup.ExecuteNonQuery();
        }
        using (var check = db.CreateCommand())
        {
            check.CommandText = "SELECT Title FROM Tasks LIMIT 0";
            using var reader = check.ExecuteReader();
        }

        string? backupPath = null;
        if (apply)
        {
            backupPath = Path.Combine(directory, $"planner-task-backup-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.db");
            using var backup = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = backupPath, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false
            }.ToString());
            backup.Open();
            db.BackupDatabase(backup);
            var options = new DbContextOptionsBuilder<PlannerDb>().UseSqlite(db).Options;
            using var planner = new PlannerDb(options);
            planner.Database.Migrate();
        }

        using var transaction = apply ? db.BeginTransaction() : null;
        SqliteCommand Command(string sql, params (string, object?)[] values)
        {
            var cmd = db.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = sql;
            foreach (var (name, value) in values) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            return cmd;
        }

        int added = 0, skipped = 0, missing = 0;
        foreach (var project in seeds)
        {
            using var find = Command("SELECT Id FROM Projects WHERE trim(Name) = $name COLLATE NOCASE ORDER BY Id LIMIT 1", ("$name", project.Project));
            var id = find.ExecuteScalar();
            if (id is null) { missing++; continue; }
            foreach (var task in project.Tasks)
            {
                using var exists = Command("SELECT Id FROM Tasks WHERE ProjectId = $id AND trim(Title) = $title COLLATE NOCASE LIMIT 1",
                    ("$id", id), ("$title", task.Title));
                if (exists.ExecuteScalar() is not null) { skipped++; continue; }
                if (apply)
                {
                    using var insert = Command("INSERT INTO Tasks (ProjectId, Title, Status, DueDate, CompletedDate, IsMilestone) VALUES ($id, $title, $status, NULL, $completed, 0)",
                        ("$id", id), ("$title", task.Title), ("$status", task.Status),
                        ("$completed", task.CompletedDate?.ToString("yyyy-MM-dd")));
                    insert.ExecuteNonQuery();
                }
                added++;
            }
        }
        transaction?.Commit();
        Console.WriteLine($"{(apply ? "Added" : "Would add")}: {added} tasks; {skipped} existing; {missing} projects not found.");
        if (backupPath != null) Console.WriteLine($"Backup: {backupPath}");
        return 0;
    }
}

