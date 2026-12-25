namespace MidnightMetroEditor.Services;

/// <summary>Labels copied from the game's first-person enums and story-call ids.</summary>
public static class FirstPersonSaveLabels
{
    public static readonly string[] KnownMissionIds =
    {
        "station-steps",
        "desk-cover",
        "lobby-blotter",
        "market-awnings",
        "shop-alarm",
        "grocer-account",
        "alley-mark",
        "house-row",
        "spare-notebook",
        "late-noise",
        "taped-stoop",
        "hall-notice",
        "night-bag",
        "jail-road",
        "transfer-log",
        "canal-note",
        "lantern-clerk",
        "gate-lamps",
        "platform-clock",
        "empty-tunnel",
        "canal-turnstile",
        "halt-bench"
    };

    public static readonly string[] KnownScenarioEntries =
    {
        "lantern-house",
        "courthouse"
    };

    public static string ScenarioEntryTitle(string id) => id switch
    {
        "lantern-house" => "Lantern House entry",
        "courthouse" => "Courthouse entry",
        _ => id
    };

    public static readonly string[] PlaceNames =
    {
        "StationStreet",
        "PoliceStation",
        "MarketStreet",
        "EastShop",
        "CornerGrocer",
        "ShopAlley",
        "BrickRow",
        "PlayerRooms",
        "NeighborHouse",
        "StoopTape",
        "WardHall",
        "HarborTrust",
        "JailRoad",
        "CityJail",
        "CanalCorner",
        "LanternHouse",
        "LineGate",
        "LineHall",
        "EmptyTunnel",
        "CanalHall",
        "CanalHalt",
        "Courthouse"
    };

    public static string Outfit(int outfit) => outfit switch
    {
        0 => "Street clothes",
        1 => "Police outfit",
        2 => "Rain shell",
        3 => "Towel",
        _ => outfit.ToString()
    };

    public static string DeskPath(int path) => path switch
    {
        0 => "None",
        1 => "On time",
        2 => "Late",
        3 => "Assignment",
        _ => path.ToString()
    };

    public static string Place(int place) =>
        place >= 0 && place < PlaceNames.Length ? $"{place} · {PlaceNames[place]}" : place.ToString();

    public static string MissionTitle(string id) => id switch
    {
        "station-steps" => "Check the station steps",
        "desk-cover" => "Cover the front desk",
        "lobby-blotter" => "Read the lobby blotter",
        "market-awnings" => "Check the market awnings",
        "shop-alarm" => "Close the shop alarm",
        "grocer-account" => "Take the grocer's account",
        "alley-mark" => "Check the alley mark",
        "house-row" => "Walk the house row",
        "spare-notebook" => "Collect the spare notebook",
        "late-noise" => "Ask about the late noise",
        "taped-stoop" => "Check the taped stoop",
        "hall-notice" => "Read the posted notice",
        "night-bag" => "Confirm the night bag",
        "jail-road" => "Walk the jail road",
        "transfer-log" => "Confirm the transfer log",
        "canal-note" => "Note Canal Corner from the walk",
        "lantern-clerk" => "Ask the clerk if the house is quiet",
        "gate-lamps" => "Check the gate lamps",
        "platform-clock" => "Check the platform clock",
        "empty-tunnel" => "Confirm the tunnel is empty",
        "canal-turnstile" => "Check the canal turnstile",
        "halt-bench" => "Check the halt bench",
        _ => id
    };
}
