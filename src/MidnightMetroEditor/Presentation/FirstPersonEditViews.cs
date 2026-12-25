using System.ComponentModel;
using MidnightMetroEditor.Models;
using MidnightMetroEditor.Services;

namespace MidnightMetroEditor.Presentation;

/// <summary>PropertyGrid wrappers so first-person JSON fields are editable.</summary>
public sealed class FirstPersonCharacterEdit
{
    readonly FirstPersonSaveData _data;

    public FirstPersonCharacterEdit(FirstPersonSaveData data) => _data = data;

    [Category("File")]
    public int Version { get => _data.version; set => _data.version = value; }

    [Category("Character")]
    [Description("0 male, 1 female.")]
    public int AppearanceSex { get => _data.appearanceSex; set => _data.appearanceSex = value; }

    [Category("Character")]
    [Description("0 CitySim-male1, 1 CitySim-female1.")]
    public int BodyId { get => _data.bodyId; set => _data.bodyId = value; }

    [Category("Character")]
    public string Dna { get => _data.dna; set => _data.dna = value ?? ""; }

    [Category("Character")]
    public int GivenNameId { get => _data.givenNameId; set => _data.givenNameId = value; }

    [Category("Character")]
    public int FamilyNameId { get => _data.familyNameId; set => _data.familyNameId = value; }

    [Category("Character")]
    public float AgeYears { get => _data.ageYears; set => _data.ageYears = value; }

    [Category("Character")]
    [Description("0 street clothes, 1 police outfit, 2 rain shell, 3 towel.")]
    public int Outfit { get => _data.outfit; set => _data.outfit = value; }

    [Category("Character")]
    [ReadOnly(true)]
    public string OutfitLabel => FirstPersonSaveLabels.Outfit(_data.outfit);
}

public sealed class FirstPersonShiftEdit
{
    readonly FirstPersonSaveData _data;

    public FirstPersonShiftEdit(FirstPersonSaveData data) => _data = data;

    [Category("Shift")] public bool EnteredStation { get => _data.enteredStation; set => _data.enteredStation = value; }
    [Category("Shift")] public bool TalkedToDesk { get => _data.talkedToDesk; set => _data.talkedToDesk = value; }
    [Category("Shift")] public bool IdentityChecked { get => _data.identityChecked; set => _data.identityChecked = value; }
    [Category("Shift")] public bool SignedOn { get => _data.signedOn; set => _data.signedOn = value; }

    [Category("Shift")]
    [Description("0 none, 1 on time, 2 late, 3 assignment.")]
    public int DeskPath { get => _data.deskPath; set => _data.deskPath = value; }

    [Category("Shift")]
    [ReadOnly(true)]
    public string DeskPathLabel => FirstPersonSaveLabels.DeskPath(_data.deskPath);

    [Category("Shift")] public bool LockerHint { get => _data.lockerHint; set => _data.lockerHint = value; }
    [Category("Shift")] public bool OfficerLead { get => _data.officerLead; set => _data.officerLead = value; }
    [Category("Shift")] public string BoardHint { get => _data.boardHint; set => _data.boardHint = value ?? ""; }
    [Category("Shift")] public bool WearingTowel { get => _data.wearingTowel; set => _data.wearingTowel = value; }
    [Category("Shift")] public bool Showered { get => _data.showered; set => _data.showered = value; }
    [Category("Shift")] public bool InPoliceOutfit { get => _data.inPoliceOutfit; set => _data.inPoliceOutfit = value; }
    [Category("Shift")] public bool TalkedToSergeant { get => _data.talkedToSergeant; set => _data.talkedToSergeant = value; }
    [Category("Shift")] public bool RollCallStarted { get => _data.rollCallStarted; set => _data.rollCallStarted = value; }
    [Category("Shift")] public bool BriefingHeard { get => _data.briefingHeard; set => _data.briefingHeard = value; }
    [Category("Shift")] public bool WhiteboardChecked { get => _data.whiteboardChecked; set => _data.whiteboardChecked = value; }
    [Category("Shift")] public bool MissionAssigned { get => _data.missionAssigned; set => _data.missionAssigned = value; }
    [Category("Shift")] public bool BriefingEnded { get => _data.briefingEnded; set => _data.briefingEnded = value; }
    [Category("Shift")] public string LastLine { get => _data.lastLine; set => _data.lastLine = value ?? ""; }
    [Category("Shift")] public string MissionLine { get => _data.missionLine; set => _data.missionLine = value ?? ""; }

    [Category("Desk watch")] public bool DeskManning { get => _data.deskManning; set => _data.deskManning = value; }
    [Category("Desk watch")] public bool DeskDone { get => _data.deskDone; set => _data.deskDone = value; }
    [Category("Desk watch")] public float DeskHours { get => _data.deskHours; set => _data.deskHours = value; }
    [Category("Desk watch")] public int DeskCase { get => _data.deskCase; set => _data.deskCase = value; }
}

public sealed class FirstPersonCastStatsEdit
{
    readonly FirstPersonSaveData _data;

    public FirstPersonCastStatsEdit(FirstPersonSaveData data) => _data = data;

    [Category("Cast")]
    [Description("Police skill stored on the first-person save.")]
    public int PoliceSkill { get => _data.policeSkill; set => _data.policeSkill = value; }

    [Category("Cast")]
    [ReadOnly(true)]
    [Description("Cast seed stays with the saved cast.")]
    public string CastSeed => _data.cast == null ? "" : _data.cast.castSeed.ToString();
}

public sealed class FirstPersonStoryEdit
{
    readonly FirstPersonSaveData _data;

    public FirstPersonStoryEdit(FirstPersonSaveData data) => _data = data;

    [Category("Scenario unlocks")]
    public bool WatchClosed { get => _data.watchClosed; set => _data.watchClosed = value; }

    [Category("Scenario unlocks")]
    [ReadOnly(true)]
    public string UnlockedPlaceLabels =>
        string.Join(", ", _data.unlockedPlaces.Select(FirstPersonSaveLabels.Place));
}

public sealed class FirstPersonLocationEdit
{
    readonly FirstPersonSaveData _data;

    public FirstPersonLocationEdit(FirstPersonSaveData data) => _data = data;

    [Category("Location")]
    [ReadOnly(true)]
    public bool HasStoryPlace => _data.hasStoryPlace;

    [Category("Location")]
    [ReadOnly(true)]
    public int StoryPlace => _data.storyPlace;

    [Category("Location")]
    [ReadOnly(true)]
    public string StoryPlaceLabel => FirstPersonSaveLabels.Place(_data.storyPlace);

    [Category("Location")]
    [ReadOnly(true)]
    public bool HasInteriorStage => _data.hasInteriorStage;

    [Category("Location")]
    [ReadOnly(true)]
    public int InteriorStage => _data.interiorStage;

    [Category("Location")]
    [ReadOnly(true)]
    public string Activity => _data.activity ?? "";

    [Category("Placement")]
    [ReadOnly(true)]
    public string PatrolRoute => string.Join(", ", _data.patrolRoute ?? Array.Empty<string>());
}

public sealed class FirstPersonRelationRow
{
    public string Name { get; set; } = "";
    public int Interactions { get; set; }
    public int Affection { get; set; }
    public int Trust { get; set; }
    public int Respect { get; set; }
    public string LastInteraction { get; set; } = "";
    public bool HasPhone { get; set; }
    public bool HasEmail { get; set; }

    public static FirstPersonRelationRow From(FirstPersonRelationData data) => new()
    {
        Name = data.name ?? "",
        Interactions = data.interactions,
        Affection = data.affection,
        Trust = data.trust,
        Respect = data.respect,
        LastInteraction = data.lastInteraction ?? "",
        HasPhone = data.hasPhone,
        HasEmail = data.hasEmail
    };

    public FirstPersonRelationData ToData() => new()
    {
        name = Name ?? "",
        interactions = Interactions,
        affection = Affection,
        trust = Trust,
        respect = Respect,
        lastInteraction = LastInteraction ?? "",
        hasPhone = HasPhone,
        hasEmail = HasEmail
    };
}

public sealed class FirstPersonNpcRow
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public bool Female { get; set; }
    public string Dna { get; set; } = "";
    public string Look { get; set; } = "";
    public int Outfit { get; set; }

    public static FirstPersonNpcRow From(FirstPersonNpcData data) => new()
    {
        Name = data.name ?? "",
        Role = data.role ?? "",
        Female = data.female,
        Dna = data.dna ?? "",
        Look = data.look ?? "",
        Outfit = data.outfit
    };
}

public sealed class FirstPersonUnlockRow
{
    public bool Unlocked { get; set; }
    public int Id { get; set; }
    public string Place { get; set; } = "";
}

public sealed class FirstPersonClosedCallRow
{
    public bool Closed { get; set; }
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
}

public sealed class FirstPersonMissionRow
{
    public bool Done { get; set; }
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
}

public sealed class FirstPersonCastMemberRow
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public bool Female { get; set; }
    public string Dna { get; set; } = "";
    public string Look { get; set; } = "";
    public bool Scenario { get; set; }
    public bool Progression { get; set; }

    public static FirstPersonCastMemberRow From(FirstPersonCastMemberData data) => new()
    {
        Id = data.id ?? "",
        Name = data.name ?? "",
        Role = data.role ?? "",
        Female = data.female,
        Dna = data.dna ?? "",
        Look = data.look ?? "",
        Scenario = data.scenario,
        Progression = data.progression
    };
}

public sealed class FirstPersonStoryRollRow
{
    public string Id { get; set; } = "";
    public string Line { get; set; } = "";

    public static FirstPersonStoryRollRow From(FirstPersonStoryRollPickData data) => new()
    {
        Id = data.id ?? "",
        Line = data.line ?? ""
    };
}

public sealed class FirstPersonScenarioEntryRow
{
    public bool Open { get; set; }
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
}

public sealed class FirstPersonScenarioItemRow
{
    public string Id { get; set; } = "";
    public int Place { get; set; }
    public string PlaceLabel { get; set; } = "";
    public float X { get; set; }
    public float Z { get; set; }
    public string Label { get; set; } = "";

    public static FirstPersonScenarioItemRow From(FirstPersonScenarioItemData data) => new()
    {
        Id = data.id ?? "",
        Place = data.place,
        PlaceLabel = FirstPersonSaveLabels.Place(data.place),
        X = data.x,
        Z = data.z,
        Label = data.label ?? ""
    };
}
