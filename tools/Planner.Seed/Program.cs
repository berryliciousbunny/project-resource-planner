using Microsoft.Data.Sqlite;
using System.Text.Json;

if (args.Length > 0 && args[0] == "--import-erp-recap")
    return RecapImporter.Run(args);

if (args.Length > 0 && args[0] is "--tasks-preview" or "--tasks-apply")
    return TaskSeeder.Run(args);

if (args.Length != 2 || args[0] is not ("--preview" or "--apply"))
{
    Console.Error.WriteLine("Usage: Planner.Seed --preview|--apply <seed-data-directory>");
    return 1;
}

var directory = Environment.GetEnvironmentVariable("PLANNER_DATA_DIR")
    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ProjectResourcePlanner");
var database = Path.Combine(directory, "planner.db");
if (!File.Exists(database))
{
    Console.Error.WriteLine("Planner database was not found. Start the planner once before seeding.");
    return 1;
}

var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
var projects = JsonSerializer.Deserialize<SeedProject[]>(File.ReadAllText(Path.Combine(args[1], "projects.local.json")), options)
    ?? throw new InvalidDataException("Project seed is empty.");
var verses = JsonSerializer.Deserialize<SeedVerse[]>(File.ReadAllText(Path.Combine(args[1], "verses.json")), options)
    ?? throw new InvalidDataException("Verse seed is empty.");
if (verses.Length != 100 || verses.Any(v => string.IsNullOrWhiteSpace(v.Text) || string.IsNullOrWhiteSpace(v.Reference))
    || verses.Select(v => v.Reference).Distinct(StringComparer.OrdinalIgnoreCase).Count() != 100)
    throw new InvalidDataException("Expected 100 distinct, nonempty verses.");

var apply = args[0] == "--apply";
SQLitePCL.Batteries_V2.Init();
using var connection = new SqliteConnection(new SqliteConnectionStringBuilder
{
    DataSource = database, Mode = apply ? SqliteOpenMode.ReadWrite : SqliteOpenMode.ReadOnly, Pooling = false
}.ToString());
connection.Open();
using (var setup = connection.CreateCommand())
{
    setup.CommandText = "PRAGMA busy_timeout=10000; PRAGMA foreign_keys=ON;";
    setup.ExecuteNonQuery();
}

// Verify the tables are present before making a backup or modifying anything.
foreach (var table in new[] { "Projects", "Categories", "Resources", "Verses", "Activities" })
{
    using var check = connection.CreateCommand();
    check.CommandText = $"SELECT * FROM {table} LIMIT 0";
    using var reader = check.ExecuteReader();
}

string? backupPath = null;
if (apply)
{
    backupPath = Path.Combine(directory, $"planner-seed-backup-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.db");
    using var backup = new SqliteConnection(new SqliteConnectionStringBuilder
    {
        DataSource = backupPath, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false
    }.ToString());
    backup.Open();
    connection.BackupDatabase(backup);
}

using var transaction = apply ? connection.BeginTransaction() : null;
SqliteCommand Command(string sql, params (string Name, object? Value)[] values)
{
    var cmd = connection.CreateCommand();
    cmd.Transaction = transaction;
    cmd.CommandText = sql;
    foreach (var (name, value) in values) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
    return cmd;
}
object? Scalar(string sql, params (string, object?)[] values)
{
    using var cmd = Command(sql, values);
    return cmd.ExecuteScalar();
}
void Execute(string sql, params (string, object?)[] values)
{
    using var cmd = Command(sql, values);
    cmd.ExecuteNonQuery();
}

int projectCount = 0, resourceCount = 0, verseCount = 0;
foreach (var project in projects)
{
    var id = Scalar("SELECT Id FROM Projects WHERE trim(Name) = $name COLLATE NOCASE LIMIT 1", ("$name", project.Name));
    if (id is null)
    {
        projectCount++;
        if (!apply) { resourceCount += project.Folders.Length; continue; }
        var category = Scalar("SELECT Id FROM Categories WHERE Name = $name COLLATE NOCASE LIMIT 1", ("$name", project.Category));
        if (category is null)
        {
            Execute("INSERT INTO Categories (Name) VALUES ($name)", ("$name", project.Category));
            category = Scalar("SELECT last_insert_rowid()");
        }
        var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fffffff", System.Globalization.CultureInfo.InvariantCulture);
        Execute("INSERT INTO Projects (Name, Description, Tags, CategoryId, Status, Priority, DueDate, UpdatedAt) VALUES ($name, $description, '', $category, 'Active', 'Medium', NULL, $now)",
            ("$name", project.Name), ("$description", $"Imported from {project.Source} project list."), ("$category", category), ("$now", now));
        id = Scalar("SELECT last_insert_rowid()");
        Execute("INSERT INTO Activities (ProjectId, Summary, OccurredAt) VALUES ($id, 'Project imported', $now)", ("$id", id), ("$now", now));
    }
    foreach (var folder in project.Folders)
    {
        var exists = Scalar("SELECT Id FROM Resources WHERE ProjectId = $id AND Location = $folder COLLATE NOCASE LIMIT 1", ("$id", id), ("$folder", folder));
        if (exists is not null) continue;
        resourceCount++;
        if (apply)
            Execute("INSERT INTO Resources (ProjectId, Label, Kind, Location, Pinned, Metadata, RefreshedAt) VALUES ($id, 'Project folder', 'Local folder', $folder, 0, '', NULL)",
                ("$id", id), ("$folder", folder));
    }
}
foreach (var verse in verses)
{
    if (Scalar("SELECT Id FROM Verses WHERE trim(Reference) = $reference COLLATE NOCASE LIMIT 1", ("$reference", verse.Reference)) is not null) continue;
    verseCount++;
    if (apply)
        Execute("INSERT INTO Verses (Text, Reference, Translation, Archived) VALUES ($text, $reference, $translation, 0)",
            ("$text", verse.Text), ("$reference", verse.Reference), ("$translation", verse.Translation));
}
transaction?.Commit();
Console.WriteLine($"{(apply ? "Added" : "Would add")}: {projectCount} projects, {resourceCount} folder links, {verseCount} verses.");
if (backupPath is not null) Console.WriteLine($"Backup: {backupPath}");
return 0;

record SeedProject(string Name, string Category, string Source, string[] Folders);
record SeedVerse(string Reference, string Text, string Translation);

