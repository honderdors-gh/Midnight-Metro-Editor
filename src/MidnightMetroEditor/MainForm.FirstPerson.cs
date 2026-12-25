using System.ComponentModel;
using MidnightMetroEditor.Models;
using MidnightMetroEditor.Presentation;
using MidnightMetroEditor.Services;

namespace MidnightMetroEditor;

public sealed partial class MainForm
{
    BindingList<FirstPersonRelationRow>? _firstPersonRelations;
    BindingList<FirstPersonMissionRow>? _firstPersonMissions;
    BindingList<FirstPersonUnlockRow>? _firstPersonUnlocks;
    BindingList<FirstPersonClosedCallRow>? _firstPersonClosedCalls;
    DataGridView? _firstPersonGrid;

    void BuildFirstPersonTree()
    {
        _tree.Nodes.Clear();
        _tree.Nodes.Add("fp_overview", "Overview");
        _tree.Nodes.Add("fp_character", "Character");
        _tree.Nodes.Add("fp_shift", "Shift");
        _tree.Nodes.Add("fp_cast", "Cast stats");
        _tree.Nodes.Add("fp_npcs", "NPCs");
        _tree.Nodes.Add("fp_missions", "Missions");
        _tree.Nodes.Add("fp_story", "Scenario unlocks");
        _tree.Nodes.Add("fp_location", "Location");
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
            case "fp_cast":
            case "fp_relations":
                ShowFirstPersonCastStats();
                return true;
            case "fp_npcs":
                ShowFirstPersonNpcs();
                return true;
            case "fp_missions":
                ShowFirstPersonMissions();
                return true;
            case "fp_story":
                ShowFirstPersonStory();
                return true;
            case "fp_location":
                ShowFirstPersonLocation();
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
            "Continue first-person needs a non-empty dna string. Outfit: 0 street, 1 police, 2 rain shell, 3 towel.\r\n" +
            "NPC names, DNA, and looks stay on the NPCs page and cannot be changed here."));
    }

    void ShowFirstPersonShift()
    {
        if (_doc.FirstPersonFile == null) return;
        _propertyGrid.SelectedObject = new FirstPersonShiftEdit(_doc.FirstPersonFile);
        _contentHost.Controls.Add(CreateFirstPersonHint(
            "Shift flags, desk path, last lines, and desk-watch progress.\r\n\r\n" +
            "Desk path: 0 none, 1 on time, 2 late, 3 assignment. Desk hours run 0–8 in the game."));
    }

    void ShowFirstPersonCastStats()
    {
        if (_doc.FirstPersonFile == null) return;

        _firstPersonRelations = new BindingList<FirstPersonRelationRow>(
            _doc.FirstPersonFile.relations.Select(FirstPersonRelationRow.From).ToList());
        _firstPersonRelations.ListChanged += (_, _) => CommitFirstPersonRelations();

        _firstPersonGrid = CreateFirstPersonGrid(allowAddRemove: false);
        _firstPersonGrid.DataSource = _firstPersonRelations;
        _firstPersonGrid.DataBindingComplete += (_, _) =>
        {
            if (_firstPersonGrid.Columns["Name"] != null)
                _firstPersonGrid.Columns["Name"].ReadOnly = true;
        };
        _firstPersonGrid.CellValueChanged += (_, _) => CommitFirstPersonRelations();
        _firstPersonGrid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (_firstPersonGrid.IsCurrentCellDirty)
                _firstPersonGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };

        _propertyGrid.SelectedObject = new FirstPersonCastStatsEdit(_doc.FirstPersonFile);
        _contentHost.Controls.Add(WrapFirstPersonGrid(
            _firstPersonGrid,
            "Cast stats: affection, trust, respect, interactions, last interaction, phone, and email. Names stay read-only."));
    }

    void ShowFirstPersonNpcs()
    {
        if (_doc.FirstPersonFile == null) return;

        var rows = (_doc.FirstPersonFile.npcs ?? Array.Empty<FirstPersonNpcData>())
            .Select(FirstPersonNpcRow.From)
            .ToList();
        _firstPersonGrid = CreateFirstPersonGrid(allowAddRemove: false);
        _firstPersonGrid.ReadOnly = true;
        _firstPersonGrid.DataSource = new BindingList<FirstPersonNpcRow>(rows);
        _contentHost.Controls.Add(WrapFirstPersonGrid(
            _firstPersonGrid,
            "Saved NPCs. Name, DNA, look, and sex stay read-only. Ethnicity is stored in DNA."));
    }

    void ShowFirstPersonStory()
    {
        if (_doc.FirstPersonFile == null) return;

        var unlocked = new HashSet<int>(_doc.FirstPersonFile.unlockedPlaces ?? Array.Empty<int>());
        var placeRows = new List<FirstPersonUnlockRow>();
        for (var i = 0; i < FirstPersonSaveLabels.PlaceNames.Length; i++)
        {
            placeRows.Add(new FirstPersonUnlockRow
            {
                Unlocked = unlocked.Contains(i),
                Id = i,
                Place = FirstPersonSaveLabels.PlaceNames[i]
            });
            unlocked.Remove(i);
        }

        foreach (var extra in unlocked)
        {
            placeRows.Add(new FirstPersonUnlockRow
            {
                Unlocked = true,
                Id = extra,
                Place = extra.ToString()
            });
        }

        _firstPersonUnlocks = new BindingList<FirstPersonUnlockRow>(placeRows);
        _firstPersonUnlocks.ListChanged += (_, _) => CommitFirstPersonUnlocks();

        var placeGrid = CreateFirstPersonGrid(allowAddRemove: false);
        placeGrid.DataSource = _firstPersonUnlocks;
        placeGrid.DataBindingComplete += (_, _) =>
        {
            if (placeGrid.Columns["Id"] != null)
                placeGrid.Columns["Id"].ReadOnly = true;
            if (placeGrid.Columns["Place"] != null)
                placeGrid.Columns["Place"].ReadOnly = true;
        };
        placeGrid.CellValueChanged += (_, _) => CommitFirstPersonUnlocks();
        placeGrid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (placeGrid.IsCurrentCellDirty)
                placeGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };

        var closed = new HashSet<string>(
            _doc.FirstPersonFile.talkMemory?.closedCalls ?? Array.Empty<string>(),
            StringComparer.Ordinal);
        var closedRows = new List<FirstPersonClosedCallRow>();
        foreach (var id in FirstPersonSaveLabels.KnownMissionIds)
        {
            closedRows.Add(new FirstPersonClosedCallRow
            {
                Closed = closed.Contains(id),
                Id = id,
                Title = FirstPersonSaveLabels.MissionTitle(id)
            });
            closed.Remove(id);
        }

        foreach (var extra in closed)
        {
            if (string.IsNullOrWhiteSpace(extra))
                continue;
            closedRows.Add(new FirstPersonClosedCallRow
            {
                Closed = true,
                Id = extra,
                Title = extra
            });
        }

        _firstPersonClosedCalls = new BindingList<FirstPersonClosedCallRow>(closedRows);
        _firstPersonClosedCalls.ListChanged += (_, _) => CommitFirstPersonClosedCalls();

        var closedGrid = CreateFirstPersonGrid(allowAddRemove: false);
        closedGrid.DataSource = _firstPersonClosedCalls;
        closedGrid.DataBindingComplete += (_, _) =>
        {
            if (closedGrid.Columns["Id"] != null)
                closedGrid.Columns["Id"].ReadOnly = true;
            if (closedGrid.Columns["Title"] != null)
                closedGrid.Columns["Title"].ReadOnly = true;
        };
        closedGrid.CellValueChanged += (_, _) => CommitFirstPersonClosedCalls();
        closedGrid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (closedGrid.IsCurrentCellDirty)
                closedGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };

        _propertyGrid.SelectedObject = new FirstPersonStoryEdit(_doc.FirstPersonFile);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 280
        };
        split.Panel1.Controls.Add(WrapFirstPersonGrid(
            placeGrid,
            "Scenario place unlocks stored in unlockedPlaces. Tick a place to open it."));
        split.Panel2.Controls.Add(WrapFirstPersonGrid(
            closedGrid,
            "Closed scenario calls stored in talkMemory.closedCalls, when that list is in the save."));
        _contentHost.Controls.Add(split);
    }

    void ShowFirstPersonLocation()
    {
        if (_doc.FirstPersonFile == null) return;
        _propertyGrid.SelectedObject = new FirstPersonLocationEdit(_doc.FirstPersonFile);
        _contentHost.Controls.Add(CreateFirstPersonHint(
            "Location and placement stay read-only: story place, interior stage, activity, and patrol route."));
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

        _firstPersonGrid = CreateFirstPersonGrid(allowAddRemove: true);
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

        var edited = _firstPersonRelations.ToDictionary(row => row.Name ?? "", StringComparer.Ordinal);
        foreach (var relation in _doc.FirstPersonFile.relations)
        {
            if (relation == null || !edited.TryGetValue(relation.name ?? "", out var row))
                continue;
            relation.interactions = row.Interactions;
            relation.affection = row.Affection;
            relation.trust = row.Trust;
            relation.respect = row.Respect;
            relation.lastInteraction = row.LastInteraction ?? "";
            relation.hasPhone = row.HasPhone;
            relation.hasEmail = row.HasEmail;
        }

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

    void CommitFirstPersonUnlocks()
    {
        if (_doc.FirstPersonFile == null || _firstPersonUnlocks == null)
            return;

        _doc.FirstPersonFile.unlockedPlaces = _firstPersonUnlocks
            .Where(row => row.Unlocked)
            .Select(row => row.Id)
            .Distinct()
            .OrderBy(id => id)
            .ToArray();
        MarkDirty();
    }

    void CommitFirstPersonClosedCalls()
    {
        if (_doc.FirstPersonFile?.talkMemory == null || _firstPersonClosedCalls == null)
            return;

        _doc.FirstPersonFile.talkMemory.closedCalls = _firstPersonClosedCalls
            .Where(row => row.Closed && !string.IsNullOrWhiteSpace(row.Id))
            .Select(row => row.Id.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        MarkDirty();
    }

    DataGridView CreateFirstPersonGrid(bool allowAddRemove)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = false,
            AllowUserToAddRows = allowAddRemove,
            AllowUserToDeleteRows = allowAddRemove,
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
