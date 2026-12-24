using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Planner.Web;

internal static class RecapImporter
{
    public static int Run(string[] args)
    {
        if (args.Length != 2) throw new ArgumentException("Provide the pasted recap file.");
        var content = File.ReadAllText(args[1]).Trim();
        if (string.IsNullOrWhiteSpace(content)) throw new InvalidDataException("Recap is empty.");
        const string marker = "# 12. What we should build next";
        var split = content.IndexOf(marker, StringComparison.Ordinal);
        var accomplishments = split < 0 ? content : content[..split].TrimEnd();
        var nextActions = split < 0 ? "" : content[split..].Trim();

        var directory = Environment.GetEnvironmentVariable("PLANNER_DATA_DIR")
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ProjectResourcePlanner");
        var path = Path.Combine(directory, "planner.db");
        if (!File.Exists(path)) throw new FileNotFoundException("Planner database not found.", path);
        SQLitePCL.Batteries_V2.Init();
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path, Mode = SqliteOpenMode.ReadWrite, Pooling = false
        }.ToString();
        var options = new DbContextOptionsBuilder<PlannerDb>().UseSqlite(connectionString).Options;
        var factory = new PooledDbContextFactory<PlannerDb>(options);
        using (var db = factory.CreateDbContext())
        {
            var projects = db.Projects.AsNoTracking().Where(p => p.Name == "ERP Inventory & Procurement").ToList();
            if (projects.Count != 1) throw new InvalidOperationException("Expected exactly one ERP Inventory & Procurement project.");
            var id = projects[0].Id;
            if (db.Recaps.AsNoTracking().Any(r => r.ProjectId == id && r.Accomplishments == accomplishments && r.NextActions == nextActions))
            {
                Console.WriteLine("This recap already exists. Nothing changed.");
                return 0;
            }

            var backupPath = Path.Combine(directory, $"planner-recap-backup-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.db");
            using (var source = new SqliteConnection(connectionString))
            using (var backup = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = backupPath, Pooling = false }.ToString()))
            {
                source.Open();
                backup.Open();
                source.BackupDatabase(backup);
            }
            var store = new PlannerService(factory, new PlannerPaths(directory));
            store.Save(new Recap { ProjectId = id, Accomplishments = accomplishments, NextActions = nextActions }, "Recap imported");
            Console.WriteLine("ERP recap added.");
            Console.WriteLine("Backup: " + backupPath);
        }
        return 0;
    }
}

