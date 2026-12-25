namespace MidnightMetroEditor.Models;

/// <summary>
/// Mirrors <c>MidnightMetro.Presentation.FirstPersonSave.Data</c> from the game.
/// Unity JsonUtility field names; plain JSON, not the city-builder gzip wrapper.
/// Fields that the current save does not yet store stay unused until the game writes them.
/// </summary>
public sealed class FirstPersonSaveData
{
    public int version = 1;
    public int appearanceSex;
    public int bodyId;
    public string dna = "";
    public int givenNameId;
    public int familyNameId;
    public float ageYears;
    public int outfit;
    public bool enteredStation;
    public bool talkedToDesk;
    public bool identityChecked;
    public bool signedOn;
    public int deskPath;
    public bool lockerHint;
    public bool officerLead;
    public string boardHint = "";
    public bool wearingTowel;
    public bool showered;
    public bool inPoliceOutfit;
    public bool talkedToSergeant;
    public bool rollCallStarted;
    public bool briefingHeard;
    public bool whiteboardChecked;
    public bool missionAssigned;
    public bool briefingEnded;
    public string lastLine = "";
    public string missionLine = "";
    public string[] missionDone = Array.Empty<string>();
    public int[] unlockedPlaces = Array.Empty<int>();
    public bool watchClosed;
    public bool deskManning;
    public bool deskDone;
    public float deskHours;
    public int deskCase;
    public FirstPersonDeskCasesData? deskCases;
    public bool civilianChanged;
    public bool leftStation;
    public bool usedMetro;
    public bool arrivedHome;
    public bool eventRolled;
    public string eventKind = "";
    public string eventSpeaker = "";
    public string eventLine = "";
    public string eventResult = "";
    public bool eveningDone;
    public int weekday;
    public string eveningChoice = "";
    public string eveningPartner = "";
    public string nextDayEffect = "";
    public bool nextDayLate;
    public string lastShift = "";
    public string assignedShift = "";
    public FirstPersonTalkMemoryData? talkMemory;
    public string[] patrolRoute = Array.Empty<string>();
    public FirstPersonPatrolEventsData? patrolEvents;
    public FirstPersonJusticeCaseData? justiceCase;
    public int policeSkill;
    public bool hasStoryPlace;
    public int storyPlace;
    public bool hasInteriorStage;
    public int interiorStage;
    public string activity = "";
    public FirstPersonNpcData[] npcs = Array.Empty<FirstPersonNpcData>();
    public FirstPersonRelationData[] relations = Array.Empty<FirstPersonRelationData>();
    public FirstPersonCastSaveData? cast;
    public FirstPersonStoryRollsData? storyRolls;
    public FirstPersonScenarioWorldData? scenarioWorld;
}

public sealed class FirstPersonRelationData
{
    public string name = "";
    public int interactions;
    public int affection;
    public int trust;
    public int respect;
    public string lastInteraction = "";
    public bool hasPhone;
    public bool hasEmail;
}

public sealed class FirstPersonNpcData
{
    public string name = "";
    public string role = "";
    public bool female;
    public string dna = "";
    public string look = "";
    public int outfit;
}

public sealed class FirstPersonDeskCasesData
{
    public FirstPersonFiledCaseData[] today = Array.Empty<FirstPersonFiledCaseData>();
    public FirstPersonFiledCaseData[] prior = Array.Empty<FirstPersonFiledCaseData>();
    public FirstPersonOpenCaseData? open;
}

public sealed class FirstPersonFiledCaseData
{
    public string name = "";
    public string kind = "";
    public string outcome = "";
    public string officer = "";
    public string source = "";
}

public sealed class FirstPersonOpenCaseData
{
    public int phase;
    public bool caseOpen;
    public string speaker = "";
    public string line = "";
    public string[] choices = Array.Empty<string>();
    public string name = "";
    public string kind = "";
    public string opening = "";
    public string detail = "";
    public string source = "";
    public bool radio;
    public float nextWalkInAt;
    public float nextRadioAt;
}

public sealed class FirstPersonTalkMemoryData
{
    public FirstPersonTalkSaveData[] talks = Array.Empty<FirstPersonTalkSaveData>();
    public string[] closedCalls = Array.Empty<string>();
}

public sealed class FirstPersonTalkSaveData
{
    public string speaker = "";
    public string lastChoice = "";
    public int lastDay;
    public int talksToday;
}

public sealed class FirstPersonPatrolEventsData
{
    public bool eventOpen;
    public string eventKind = "";
    public string eventSpeaker = "";
    public string eventLine = "";
    public string[] eventChoices = Array.Empty<string>();
    public string eventResult = "";
    public bool officerHurt;
    public int crimeKind;
    public string suspectName = "";
    public int rosterId;
    public int accomplices;
    public bool severe;
    public int helpCount;
    public int crimeCount;
    public int[] rolledPlaces = Array.Empty<int>();
    public FirstPersonPatrolSuspectData[] suspects = Array.Empty<FirstPersonPatrolSuspectData>();
    public string[] helpNames = Array.Empty<string>();
    public bool[] helpFlags = Array.Empty<bool>();
    public string[] log = Array.Empty<string>();
}

public sealed class FirstPersonPatrolSuspectData
{
    public string name = "";
    public int rosterId;
    public int aggression;
    public int record;
    public int serial;
    public int bolster;
    public int weaken;
    public bool gang;
    public bool detained;
    public string lastChoice = "";
}

public sealed class FirstPersonCastSaveData
{
    public int castSeed;
    public FirstPersonCastMemberData[] members = Array.Empty<FirstPersonCastMemberData>();
}

public sealed class FirstPersonCastMemberData
{
    public string id = "";
    public string name = "";
    public string role = "";
    public bool female;
    public string dna = "";
    public string look = "";
    public bool scenario;
    public bool progression;
}

public sealed class FirstPersonStoryRollsData
{
    public FirstPersonStoryRollPickData[] picks = Array.Empty<FirstPersonStoryRollPickData>();
}

public sealed class FirstPersonStoryRollPickData
{
    public string id = "";
    public string line = "";
}

public sealed class FirstPersonScenarioWorldData
{
    public string[] openEntries = Array.Empty<string>();
    public FirstPersonScenarioItemData[] items = Array.Empty<FirstPersonScenarioItemData>();
}

public sealed class FirstPersonScenarioItemData
{
    public string id = "";
    public int place;
    public float x;
    public float z;
    public string label = "";
}

public sealed class FirstPersonJusticeCaseData
{
    public bool caseOpen;
    public string suspectName = "";
    public int rosterId;
    public int crimeKind;
    public int stage;
    public int verdict;
    public int evidenceScore;
    public int sentenceDays;
    public int fineAmount;
    public int mistrialCount;
    public int cityCaseId;
    public bool notesAdded;
    public string outcome = "";
}
