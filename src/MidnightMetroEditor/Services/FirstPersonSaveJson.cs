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

    static readonly HashSet<string> LockedRootKeys = new(StringComparer.Ordinal)
    {
        "hasStoryPlace",
        "storyPlace",
        "hasInteriorStage",
        "interiorStage",
        "activity",
        "patrolRoute",
        "npcs"
    };

    static readonly string[] EditableRelationKeys =
    {
        "interactions",
        "affection",
        "trust",
        "respect",
        "lastInteraction",
        "hasPhone",
        "hasEmail"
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
        {
            if (!original.ContainsKey(property.Key))
                continue;

            if (LockedRootKeys.Contains(property.Key))
                continue;

            if (property.Key == "relations")
            {
                original[property.Key] = MergeRelations(original[property.Key], property.Value);
                continue;
            }

            if (property.Key == "talkMemory")
            {
                original[property.Key] = MergeTalkMemory(original[property.Key], property.Value);
                continue;
            }

            original[property.Key] = CloneNode(property.Value);
        }

        RestoreLockedFields(originalJson, original);
        return original.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    public static string ApplyEditorConstraints(string? originalJson, string editedJson)
    {
        if (string.IsNullOrWhiteSpace(originalJson))
            return editedJson;

        var data = Deserialize(editedJson);
        return MergeOriginalWithFile(originalJson, data);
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
            $"policeSkill={data.policeSkill} relations={data.relations.Length} npcs={data.npcs.Length} place={data.storyPlace} activity={data.activity}\r\n" +
            $"dna={(string.IsNullOrEmpty(data.dna) ? "missing" : data.dna.Length + " chars")}";
    }

    static void Normalize(FirstPersonSaveData data)
    {
        data.dna ??= "";
        data.boardHint ??= "";
        data.lastLine ??= "";
        data.missionLine ??= "";
        data.eventKind ??= "";
        data.eventSpeaker ??= "";
        data.eventLine ??= "";
        data.eventResult ??= "";
        data.eveningChoice ??= "";
        data.eveningPartner ??= "";
        data.nextDayEffect ??= "";
        data.lastShift ??= "";
        data.assignedShift ??= "";
        data.activity ??= "";
        data.missionDone ??= Array.Empty<string>();
        data.unlockedPlaces ??= Array.Empty<int>();
        data.patrolRoute ??= Array.Empty<string>();
        data.npcs ??= Array.Empty<FirstPersonNpcData>();
        data.relations ??= Array.Empty<FirstPersonRelationData>();

        foreach (var relation in data.relations)
        {
            if (relation == null)
                continue;
            relation.name ??= "";
            relation.lastInteraction ??= "";
        }

        foreach (var npc in data.npcs)
        {
            if (npc == null)
                continue;
            npc.name ??= "";
            npc.role ??= "";
            npc.dna ??= "";
            npc.look ??= "";
        }

        if (data.talkMemory != null)
        {
            data.talkMemory.talks ??= Array.Empty<FirstPersonTalkSaveData>();
            data.talkMemory.closedCalls ??= Array.Empty<string>();
            foreach (var talk in data.talkMemory.talks)
            {
                if (talk == null)
                    continue;
                talk.speaker ??= "";
                talk.lastChoice ??= "";
            }
        }
    }

    static JsonNode? MergeRelations(JsonNode? originalNode, JsonNode? editedNode)
    {
        if (originalNode is not JsonArray original)
            return CloneNode(originalNode);

        var editedByName = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        if (editedNode is JsonArray edited)
        {
            foreach (var item in edited)
            {
                if (item is not JsonObject obj)
                    continue;
                var name = obj["name"]?.GetValue<string>();
                if (string.IsNullOrWhiteSpace(name) || editedByName.ContainsKey(name))
                    continue;
                editedByName[name] = obj;
            }
        }

        var merged = new JsonArray();
        foreach (var item in original)
        {
            if (item is not JsonObject originalRelation)
            {
                merged.Add(CloneNode(item));
                continue;
            }

            var copy = CloneNode(originalRelation) as JsonObject ?? new JsonObject();
            var name = originalRelation["name"]?.GetValue<string>() ?? "";
            copy["name"] = name;
            if (editedByName.TryGetValue(name, out var editedRelation))
            {
                foreach (var key in EditableRelationKeys)
                {
                    if (!originalRelation.ContainsKey(key) || !editedRelation.ContainsKey(key))
                        continue;
                    copy[key] = CloneNode(editedRelation[key]);
                }
            }

            merged.Add(copy);
        }

        return merged;
    }

    static JsonNode? MergeTalkMemory(JsonNode? originalNode, JsonNode? editedNode)
    {
        if (originalNode is not JsonObject original)
            return CloneNode(originalNode);

        var copy = CloneNode(original) as JsonObject ?? new JsonObject();
        if (editedNode is JsonObject edited
            && original.ContainsKey("closedCalls")
            && edited.ContainsKey("closedCalls"))
        {
            copy["closedCalls"] = CloneNode(edited["closedCalls"]);
        }

        return copy;
    }

    static void RestoreLockedFields(string originalJson, JsonObject target)
    {
        JsonObject? original;
        try
        {
            original = JsonNode.Parse(originalJson) as JsonObject;
        }
        catch (JsonException)
        {
            return;
        }

        if (original == null)
            return;

        foreach (var key in LockedRootKeys)
        {
            if (!original.ContainsKey(key))
                continue;
            target[key] = CloneNode(original[key]);
        }
    }

    static JsonNode? CloneNode(JsonNode? node) =>
        node == null ? null : JsonNode.Parse(node.ToJsonString());
}
