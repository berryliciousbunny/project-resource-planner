using Planner.Web;

namespace Planner.Desktop;

internal sealed class DesktopNotes : IDisposable
{
    readonly PlannerService store;
    readonly System.Windows.Forms.Timer timer = new() { Interval = 2000 };
    readonly Dictionary<int, DesktopNoteForm> forms = [];

    public DesktopNotes(PlannerService store)
    {
        this.store = store;
        timer.Tick += (_, _) => Refresh();
    }

    public void Start() { Refresh(); timer.Start(); }

    public void AddNew()
    {
        try
        {
            var note = new StickyNote { Text = "New note", DesktopVisible = true };
            store.Save(note);
            Refresh();
            if (forms.TryGetValue(note.Id, out var form)) form.StartEditing();
        }
        catch (Exception ex) { System.Diagnostics.Trace.TraceError("Desktop notes: " + ex.Message); }
    }

    void Refresh()
    {
        try
        {
            var visible = store.List<StickyNote>().Where(n => n.DesktopVisible && !n.Archived).ToDictionary(n => n.Id);
            foreach (var id in forms.Keys.Where(id => !visible.ContainsKey(id) || forms[id].IsDisposed).ToArray())
            {
                if (!forms[id].IsDisposed) forms[id].CloseForShutdown();
                forms.Remove(id);
            }
            foreach (var note in visible.Values)
            {
                if (forms.TryGetValue(note.Id, out var form)) form.RefreshNote(note);
                else
                {
                    form = new DesktopNoteForm(note, store, forms.Count);
                    forms.Add(note.Id, form);
                    form.Show();
                }
            }
        }
        catch (Exception ex) { System.Diagnostics.Trace.TraceError("Desktop notes: " + ex.Message); }
    }

    public void Dispose()
    {
        timer.Stop();
        timer.Dispose();
        foreach (var form in forms.Values) if (!form.IsDisposed) form.CloseForShutdown();
        forms.Clear();
    }
}

internal sealed class DesktopNoteForm : Form
{
    readonly int noteId;
    readonly PlannerService store;
    readonly TextBox text = new() { Multiline = true, Dock = DockStyle.Fill, BorderStyle = BorderStyle.None,
        ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 11) };
    readonly CheckBox top = new() { Text = "Always on top", AutoSize = true };
    readonly Label status = new() { AutoSize = true, Text = "Saved" };
    readonly System.Windows.Forms.Timer saveTimer = new() { Interval = 800 };
    bool updating, dirty, shuttingDown;

    protected override bool ShowWithoutActivation => true;

    public DesktopNoteForm(StickyNote note, PlannerService store, int offset)
    {
        noteId = note.Id;
        this.store = store;
        Text = "Planner sticky note";
        Icon = AppIcon.Load();
        Size = new Size(310, 250);
        MinimumSize = new Size(230, 170);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        var point = note.DesktopX.HasValue && note.DesktopY.HasValue
            ? new Point(note.DesktopX.Value, note.DesktopY.Value)
            : new Point(Screen.PrimaryScreen!.WorkingArea.Right - Width - 24 - offset * 20,
                Screen.PrimaryScreen.WorkingArea.Top + 40 + offset * 20);
        var bounds = new Rectangle(point, Size);
        if (!Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(bounds)))
            point = new Point(Screen.PrimaryScreen!.WorkingArea.Left + 30, Screen.PrimaryScreen.WorkingArea.Top + 40);
        Location = point;
        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 30, Padding = new Padding(3) };
        footer.Controls.Add(top);
        footer.Controls.Add(status);
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        body.Controls.Add(text);
        Controls.Add(body);
        Controls.Add(footer);
        RefreshNote(note);
        text.TextChanged += (_, _) =>
        {
            if (updating) return;
            dirty = true;
            status.Text = "Saving…";
            saveTimer.Stop();
            saveTimer.Start();
        };
        saveTimer.Tick += (_, _) => { saveTimer.Stop(); SaveText(); };
        top.CheckedChanged += (_, _) =>
        {
            if (updating) return;
            Update(n => n.DesktopTopMost = top.Checked);
            TopMost = top.Checked;
        };
        ResizeEnd += (_, _) => SavePosition();
        FormClosing += (_, e) =>
        {
            saveTimer.Stop();
            SaveText();
            SavePosition();
            // Windows shutting down or signing out must not count as the user removing the note.
            if (!shuttingDown && e.CloseReason == CloseReason.UserClosing) Update(n => n.DesktopVisible = false);
        };
    }

    public void RefreshNote(StickyNote note)
    {
        updating = true;
        try
        {
            if (!dirty && text.Text != note.Text) text.Text = note.Text;
            top.Checked = note.DesktopTopMost;
            TopMost = note.DesktopTopMost;
            var color = note.Color.ToLowerInvariant() switch
            {
                "blue" => Color.FromArgb(188, 220, 255),
                "mint" => Color.FromArgb(188, 235, 215),
                "rose" => Color.FromArgb(248, 200, 216),
                _ => Color.FromArgb(252, 230, 168)
            };
            BackColor = text.BackColor = color;
            text.ForeColor = Color.FromArgb(32, 43, 61);
        }
        finally { updating = false; }
    }

    void Update(Action<StickyNote> change)
    {
        try
        {
            var note = store.List<StickyNote>().FirstOrDefault(n => n.Id == noteId);
            if (note is null) return;
            change(note);
            store.Save(note);
        }
        catch (Exception ex) { status.Text = "Save failed"; System.Diagnostics.Trace.TraceError(ex.Message); }
    }

    void SaveText()
    {
        if (!dirty) return;
        try
        {
            var note = store.List<StickyNote>().FirstOrDefault(n => n.Id == noteId);
            if (note is null) return;
            note.Text = text.Text;
            store.Save(note);
            dirty = false;
            status.Text = "Saved";
        }
        catch (Exception ex) { status.Text = "Save failed"; System.Diagnostics.Trace.TraceError(ex.Message); }
    }

    void SavePosition() => Update(n => { n.DesktopX = Left; n.DesktopY = Top; });

    public void StartEditing()
    {
        Activate();
        text.Focus();
        text.SelectAll();
    }

    public void CloseForShutdown()
    {
        shuttingDown = true;
        Close();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) saveTimer.Dispose();
        base.Dispose(disposing);
    }
}

