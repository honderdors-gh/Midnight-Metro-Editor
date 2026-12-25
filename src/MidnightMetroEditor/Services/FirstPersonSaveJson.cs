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

            if (property.Key == "cast")
            {
                original[property.Key] = MergeCast(original[property.Key], property.Value);
                continue;
            }

            if (property.Key == "storyRolls")
            {
                original[property.Key] = MergeStoryRolls(original[property.Key], property.Value);
                continue;
            }

            if (property.Key == "scenarioWorld")
            {
                original[property.Key] = MergeScenarioWorld(original[property.Key], property.Value);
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
            $"policeSkill={data.policeSkill} relations={data.relations.Length} npcs={data.npcs.Length} cast={data.cast?.members.Length ?? 0} place={data.storyPlace} activity={data.activity}\r\n" +
            $"storyRolls={data.storyRolls?.picks.Length ?? 0} openEntries={data.scenarioWorld?.openEntries.Length ?? 0} items={data.scenarioWorld?.items.Length ?? 0}\r\n" +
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

        if (data.cast != null)
        {
            data.cast.members ??= Array.Empty<FirstPersonCastMemberData>();
            foreach (var member in data.cast.members)
            {
                if (member == null)
                    continue;
                member.id ??= "";
                member.name ??= "";
                member.role ??= "";
                member.dna ??= "";
                member.look ??= "";
            }
        }

        if (data.storyRolls != null)
        {
            data.storyRolls.picks ??= Array.Empty<FirstPersonStoryRollPickData>();
            foreach (var pick in data.storyRolls.picks)
            {
                if (pick == null)
                    continue;
                pick.id ??= "";
                pick.line ??= "";
            }
        }

        if (data.scenarioWorld != null)
        {
            data.scenarioWorld.openEntries ??= Array.Empty<string>();
            data.scenarioWorld.items ??= Array.Empty<FirstPersonScenarioItemData>();
            foreach (var item in data.scenarioWorld.items)
            {
                if (item == null)
                    continue;
                item.id ??= "";
                item.label ??= "";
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

    static JsonNode? MergeCast(JsonNode? originalNode, JsonNode? editedNode)
    {
        if (originalNode is not JsonObject original)
            return CloneNode(originalNode);

        var copy = CloneNode(original) as JsonObject ?? new JsonObject();
        if (original["members"] is not JsonArray originalMembers)
            return copy;

        var editedMembers = editedNode is JsonObject edited ? edited["members"] as JsonArray : null;
        var editedById = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        if (editedMembers != null)
        {
            foreach (var item in editedMembers)
            {
                if (item is not JsonObject obj)
                    continue;
                var memberId = obj["id"]?.GetValue<string>();
                if (string.IsNullOrWhiteSpace(memberId) || editedById.ContainsKey(memberId))
                    continue;
                editedById[memberId] = obj;
            }
        }

        var mergedMembers = new JsonArray();
        for (var i = 0; i < originalMembers.Count; i++)
        {
            var item = originalMembers[i];
            if (item is not JsonObject originalMember)
            {
                mergedMembers.Add(CloneNode(item));
                continue;
            }

            var member = CloneNode(originalMember) as JsonObject ?? new JsonObject();
            var id = originalMember["id"]?.GetValue<string>() ?? "";
            member["id"] = id;
            if (originalMember.ContainsKey("name"))
                member["name"] = CloneNode(originalMember["name"]);
            if (originalMember.ContainsKey("role"))
                member["role"] = CloneNode(originalMember["role"]);
            if (originalMember.ContainsKey("female"))
                member["female"] = CloneNode(originalMember["female"]);
            if (originalMember.ContainsKey("dna"))
                member["dna"] = CloneNode(originalMember["dna"]);
            if (originalMember.ContainsKey("look"))
                member["look"] = CloneNode(originalMember["look"]);

            var editedMember = FindEditedByIdOrIndex(editedById, editedMembers, id, i);
            if (editedMember != null)
            {
                if (originalMember.ContainsKey("scenario") && editedMember.ContainsKey("scenario"))
                    member["scenario"] = CloneNode(editedMember["scenario"]);
                if (originalMember.ContainsKey("progression") && editedMember.ContainsKey("progression"))
                    member["progression"] = CloneNode(editedMember["progression"]);
            }

            mergedMembers.Add(member);
        }

        copy["members"] = mergedMembers;
        if (original.ContainsKey("castSeed"))
            copy["castSeed"] = CloneNode(original["castSeed"]);
        return copy;
    }

    static JsonNode? MergeStoryRolls(JsonNode? originalNode, JsonNode? editedNode)
    {
        if (originalNode is not JsonObject original)
            return CloneNode(originalNode);

        var copy = CloneNode(original) as JsonObject ?? new JsonObject();
        if (original["picks"] is not JsonArray originalPicks)
            return copy;

        var editedPicks = editedNode is JsonObject edited ? edited["picks"] as JsonArray : null;
        var editedById = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        if (editedPicks != null)
        {
            foreach (var item in editedPicks)
            {
                if (item is not JsonObject obj)
                    continue;
                var pickId = obj["id"]?.GetValue<string>();
                if (string.IsNullOrWhiteSpace(pickId) || editedById.ContainsKey(pickId))
                    continue;
                editedById[pickId] = obj;
            }
        }

        var mergedPicks = new JsonArray();
        for (var i = 0; i < originalPicks.Count; i++)
        {
            var item = originalPicks[i];
            if (item is not JsonObject originalPick)
            {
                mergedPicks.Add(CloneNode(item));
                continue;
            }

            var pick = CloneNode(originalPick) as JsonObject ?? new JsonObject();
            var id = originalPick["id"]?.GetValue<string>() ?? "";
            pick["id"] = id;
            var editedPick = FindEditedByIdOrIndex(editedById, editedPicks, id, i);
            if (editedPick != null
                && originalPick.ContainsKey("line")
                && editedPick.ContainsKey("line"))
            {
                pick["line"] = CloneNode(editedPick["line"]);
            }

            mergedPicks.Add(pick);
        }

        copy["picks"] = mergedPicks;
        return copy;
    }

    static JsonNode? MergeScenarioWorld(JsonNode? originalNode, JsonNode? editedNode)
    {
        if (originalNode is not JsonObject original)
            return CloneNode(originalNode);

        var copy = CloneNode(original) as JsonObject ?? new JsonObject();
        if (original.ContainsKey("items"))
            copy["items"] = CloneNode(original["items"]);

        if (editedNode is JsonObject edited
            && original.ContainsKey("openEntries")
            && edited.ContainsKey("openEntries"))
        {
            copy["openEntries"] = CloneNode(edited["openEntries"]);
        }

        return copy;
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

    static JsonObject? FindEditedByIdOrIndex(
        Dictionary<string, JsonObject> editedById,
        JsonArray? editedItems,
        string id,
        int index)
    {
        if (!string.IsNullOrWhiteSpace(id) && editedById.TryGetValue(id, out var byId))
            return byId;
        if (editedItems != null && index >= 0 && index < editedItems.Count && editedItems[index] is JsonObject byIndex)
            return byIndex;
        return null;
    }

    static JsonNode? CloneNode(JsonNode? node) =>
        node == null ? null : JsonNode.Parse(node.ToJsonString());
}
