using System.ComponentModel;
using MidnightMetroEditor.Models;
using MidnightMetroEditor.Presentation;
using MidnightMetroEditor.Services;

namespace MidnightMetroEditor;

public sealed partial class MainForm
{
    BindingList<FirstPersonRelationRow>? _firstPersonRelations;
    BindingList<FirstPersonMissionRow>? _firstPersonMissions;
    DataGridView? _firstPersonGrid;

    void BuildFirstPersonTree()
    {
        _tree.Nodes.Clear();
        _tree.Nodes.Add("fp_overview", "Overview");
        _tree.Nodes.Add("fp_character", "Character");
        _tree.Nodes.Add("fp_shift", "Shift");
        _tree.Nodes.Add("fp_relations", "Relationships");
        _tree.Nodes.Add("fp_missions", "Missions");
        _tree.Nodes.Add("fp_story", "Story progress");
        _tree.Nodes.Add("raw", "Raw JSON");
        _tree.SelectedNode = _tree.Nodes[0];
        ApplySidebarTreeTooltips(_tree.Nodes);
    }

    bool TryShowFirstPersonView(string view)
    {
        if (!_doc.IsFirstPersonSave)
            return false;

        switch (view)
        {
            case "fp_overview":
            case "overview":
                ShowFirstPersonOverview();
                return true;
            case "fp_character":
                ShowFirstPersonCharacter();
                return true;
            case "fp_shift":
                ShowFirstPersonShift();
                return true;
            case "fp_relations":
                ShowFirstPersonRelations();
                return true;
            case "fp_missions":
                ShowFirstPersonMissions();
                return true;
            case "fp_story":
                ShowFirstPersonStory();
                return true;
            case "raw":
                ShowRawJson();
                return true;
            default:
                ShowFirstPersonOverview();
                return true;
        }
    }

    void ShowFirstPersonOverview()
    {
        _overviewBox.BackColor = EditorTheme.InputBackground;
        _overviewBox.ForeColor = EditorTheme.TextPrimary;
        _overviewBox.Text = _doc.GetOverviewText() + (_doc.Path != null ? $"\r\n\r\nFile: {_doc.Path}" : "");
        _contentHost.Controls.Add(_overviewBox);
    }

    void ShowFirstPersonCharacter()
    {
        if (_doc.FirstPersonFile == null) return;
        _propertyGrid.SelectedObject = new FirstPersonCharacterEdit(_doc.FirstPersonFile);
        _contentHost.Controls.Add(CreateFirstPersonHint(
            "Character fields written by the first-person save.\r\n\r\n" +
            "Continue first-person needs a non-empty dna string. Outfit: 0 street, 1 police, 2 rain shell, 3 towel."));
    }

    void ShowFirstPersonShift()
    {
        if (_doc.FirstPersonFile == null) return;
        _propertyGrid.SelectedObject = new FirstPersonShiftEdit(_doc.FirstPersonFile);
        _contentHost.Controls.Add(CreateFirstPersonHint(
            "Shift flags, desk path, last lines, and desk-watch progress.\r\n\r\n" +
            "Desk path: 0 none, 1 on time, 2 late, 3 assignment. Desk hours run 0–8 in the game."));
    }

    void ShowFirstPersonStory()
    {
        if (_doc.FirstPersonFile == null) return;
        _propertyGrid.SelectedObject = new FirstPersonStoryEdit(_doc.FirstPersonFile);
        _contentHost.Controls.Add(CreateFirstPersonHint(
            "Story progress: watchClosed and unlockedPlaces.\r\n\r\n" +
            "unlockedPlaces is a comma-separated list of MetroStoryPlace ids (0 StationStreet … 20 CanalHalt)."));
    }

    void ShowFirstPersonRelations()
    {
        if (_doc.FirstPersonFile == null) return;
        _firstPersonRelations = new BindingList<FirstPersonRelationRow>(
            _doc.FirstPersonFile.relations.Select(FirstPersonRelationRow.From).ToList());
        _firstPersonRelations.ListChanged += (_, _) => CommitFirstPersonRelations();

        _firstPersonGrid = CreateEditableFirstPersonGrid();
        _firstPersonGrid.DataSource = _firstPersonRelations;
        _firstPersonGrid.CellValueChanged += (_, _) => CommitFirstPersonRelations();
        _firstPersonGrid.UserDeletedRow += (_, _) => CommitFirstPersonRelations();

        _contentHost.Controls.Add(WrapFirstPersonGrid(
            _firstPersonGrid,
            "Station relationships written by the first-person save. Edit a cell, or add/remove rows."));
    }

    void ShowFirstPersonMissions()
    {
        if (_doc.FirstPersonFile == null) return;

        var done = new HashSet<string>(_doc.FirstPersonFile.missionDone ?? Array.Empty<string>(), StringComparer.Ordinal);
        var rows = new List<FirstPersonMissionRow>();
        foreach (var id in FirstPersonSaveLabels.KnownMissionIds)
        {
            rows.Add(new FirstPersonMissionRow
            {
                Done = done.Contains(id),
                Id = id,
                Title = FirstPersonSaveLabels.MissionTitle(id)
            });
            done.Remove(id);
        }

        foreach (var extra in done)
        {
            if (string.IsNullOrWhiteSpace(extra))
                continue;
            rows.Add(new FirstPersonMissionRow
            {
                Done = true,
                Id = extra,
                Title = extra
            });
        }

        _firstPersonMissions = new BindingList<FirstPersonMissionRow>(rows);
        _firstPersonMissions.ListChanged += (_, _) => CommitFirstPersonMissions();

        _firstPersonGrid = CreateEditableFirstPersonGrid();
        _firstPersonGrid.DataSource = _firstPersonMissions;
        _firstPersonGrid.CellValueChanged += (_, _) => CommitFirstPersonMissions();
        _firstPersonGrid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (_firstPersonGrid.IsCurrentCellDirty)
                _firstPersonGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
        _firstPersonGrid.UserDeletedRow += (_, _) => CommitFirstPersonMissions();

        _contentHost.Controls.Add(WrapFirstPersonGrid(
            _firstPersonGrid,
            "Watch calls stored in missionDone. Tick Done for a known call, or add a custom id."));
    }

    void CommitFirstPersonRelations()
    {
        if (_doc.FirstPersonFile == null || _firstPersonRelations == null)
            return;

        _doc.FirstPersonFile.relations = _firstPersonRelations.Select(row => row.ToData()).ToArray();
        MarkDirty();
    }

    void CommitFirstPersonMissions()
    {
        if (_doc.FirstPersonFile == null || _firstPersonMissions == null)
            return;

        _doc.FirstPersonFile.missionDone = _firstPersonMissions
            .Where(row => row.Done && !string.IsNullOrWhiteSpace(row.Id))
            .Select(row => row.Id.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        MarkDirty();
    }

    DataGridView CreateEditableFirstPersonGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = false,
            AllowUserToAddRows = true,
            AllowUserToDeleteRows = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoGenerateColumns = true
        };
        EditorTheme.StyleDataGridView(grid);
        grid.ReadOnly = false;
        return grid;
    }

    static Label CreateFirstPersonHint(string text) => new()
    {
        Dock = DockStyle.Fill,
        Text = text,
        AutoSize = false,
        Padding = new Padding(4)
    };

    static Control WrapFirstPersonGrid(DataGridView grid, string hint)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label { Text = hint, AutoSize = true, Padding = new Padding(0, 0, 0, 6) }, 0, 0);
        panel.Controls.Add(grid, 0, 1);
        return panel;
    }
}
