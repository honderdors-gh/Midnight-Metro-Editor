using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using MidnightMetroEditor.Models;

namespace MidnightMetroEditor.Services;

/// <summary>Read and write the game's first-person watch JSON.</summary>
public static class FirstPersonSaveJson
{
    static readonly JsonSerializerOptions Options = new()
    {
        IncludeFields = true,
        PropertyNameCaseInsensitive = false,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        WriteIndented = true
    };

    public static FirstPersonSaveData Deserialize(string json)
    {
        FirstPersonSaveFormat.EnsureFirstPersonSaveOrThrow(json);
        var data = JsonSerializer.Deserialize<FirstPersonSaveData>(json, Options)
            ?? throw new InvalidDataException("First-person save JSON deserialized to null.");
        Normalize(data);
        return data;
    }

    public static string SerializePretty(FirstPersonSaveData data)
    {
        Normalize(data);
        return JsonSerializer.Serialize(data, Options);
    }

    public static string MergeOriginalWithFile(string originalJson, FirstPersonSaveData data)
    {
        Normalize(data);
        var edited = JsonSerializer.SerializeToNode(data, Options) as JsonObject
            ?? throw new InvalidDataException("First-person save did not serialize to an object.");

        JsonObject? original = null;
        try
        {
            original = JsonNode.Parse(originalJson) as JsonObject;
        }
        catch (JsonException)
        {
            original = null;
        }

        if (original == null)
            return edited.ToJsonString(new JsonSerializerOptions { WriteIndented = true });

        foreach (var property in edited)
            original[property.Key] = property.Value == null
                ? null
                : JsonNode.Parse(property.Value.ToJsonString());

        return original.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    public static void Write(string path, FirstPersonSaveData data, string? originalJson, bool createBackup = true)
    {
        if (createBackup && File.Exists(path))
            File.Copy(path, path + ".bak", overwrite: true);

        var json = string.IsNullOrEmpty(originalJson)
            ? SerializePretty(data)
            : MergeOriginalWithFile(originalJson, data);
        FirstPersonSaveFormat.EnsureFirstPersonSaveOrThrow(json);
        File.WriteAllText(path, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    public static string Describe(FirstPersonSaveData data)
    {
        Normalize(data);
        return
            $"version={data.version} sex={data.appearanceSex} body={data.bodyId} age={data.ageYears:0.#}\r\n" +
            $"outfit={data.outfit} deskPath={data.deskPath} signedOn={data.signedOn} briefingEnded={data.briefingEnded}\r\n" +
            $"missionAssigned={data.missionAssigned} watchClosed={data.watchClosed} missionsDone={data.missionDone.Length} places={data.unlockedPlaces.Length}\r\n" +
            $"deskManning={data.deskManning} deskDone={data.deskDone} deskHours={data.deskHours:0.0} deskCase={data.deskCase}\r\n" +
            $"relations={data.relations.Length} dna={(string.IsNullOrEmpty(data.dna) ? "missing" : data.dna.Length + " chars")}";
    }

    static void Normalize(FirstPersonSaveData data)
    {
        data.dna ??= "";
        data.boardHint ??= "";
        data.lastLine ??= "";
        data.missionLine ??= "";
        data.missionDone ??= Array.Empty<string>();
        data.unlockedPlaces ??= Array.Empty<int>();
        data.relations ??= Array.Empty<FirstPersonRelationData>();
        foreach (var relation in data.relations)
        {
            if (relation == null)
                continue;
            relation.name ??= "";
            relation.lastInteraction ??= "";
        }
    }
}
