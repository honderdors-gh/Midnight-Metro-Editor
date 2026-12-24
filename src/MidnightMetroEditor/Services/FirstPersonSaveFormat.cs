namespace MidnightMetroEditor.Services;

/// <summary>Detect the first-person watch save written by <c>FirstPersonSave</c>.</summary>
public static class FirstPersonSaveFormat
{
    public const string FileName = "midnight_metro_first_person.json";

    public static bool IsFirstPersonSave(string json) =>
        !string.IsNullOrEmpty(json)
        && json.Contains("\"dna\"", StringComparison.Ordinal)
        && json.Contains("\"enteredStation\"", StringComparison.Ordinal)
        && json.Contains("\"briefingEnded\"", StringComparison.Ordinal)
        && json.Contains("\"relations\"", StringComparison.Ordinal);

    public static void EnsureFirstPersonSaveOrThrow(string json)
    {
        if (!IsFirstPersonSave(json))
            throw new InvalidDataException(
                "Not a Midnight Metro first-person save (expected dna + enteredStation + briefingEnded + relations).");
    }
}
