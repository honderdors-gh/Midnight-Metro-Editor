namespace MidnightMetroEditor.Models;

/// <summary>
/// Mirrors <c>MidnightMetro.Presentation.FirstPersonSave.Data</c> from the game.
/// Unity JsonUtility field names; plain JSON, not the city-builder gzip wrapper.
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
    public FirstPersonRelationData[] relations = Array.Empty<FirstPersonRelationData>();
}

public sealed class FirstPersonRelationData
{
    public string name = "";
    public int interactions;
    public int affection;
    public int trust;
    public int respect;
    public string lastInteraction = "";
}
