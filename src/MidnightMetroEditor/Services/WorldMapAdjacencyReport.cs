using System.Text;
using MidnightMetroEditor.Models;

namespace MidnightMetroEditor.Services;

/// <summary>
/// Lightweight mirror of game WorldLotAdjacency for Unlimiter-style validation.
/// Hierarchy: Local=0.. Collector=1 Arterial=2 Highway=3 (derived from subtype ranges).
/// </summary>
public static class WorldMapAdjacencyReport
{
    public static string Build(MetroSaveFile file)
    {
        var grid = file.grid;
        if (grid.width <= 0 || grid.height <= 0 || grid.type == null)
            return "No grid.";

        var n = grid.width * grid.height;
        var lotKind = grid.lotKind ?? new int[n];
        var roadSubtype = grid.roadSubtype ?? new int[n];
        var wayGrade = grid.wayGrade ?? new int[n];
        var zone = grid.zone ?? new int[n];
        var sb = new StringBuilder();
        var errors = 0;
        const int maxList = 80;

        for (var y = 0; y < grid.height; y++)
        for (var x = 0; x < grid.width; x++)
        {
            var idx = y * grid.width + x;
            var center = Sample(grid, lotKind, roadSubtype, wayGrade, zone, idx, x, y);
            for (var dy = -1; dy <= 1; dy++)
            for (var dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                var nx = x + dx;
                var ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= grid.width || ny >= grid.height) continue;
                var nIdx = ny * grid.width + nx;
                var neighbor = Sample(grid, lotKind, roadSubtype, wayGrade, zone, nIdx, nx, ny);
                if (IsAllowed(center, neighbor, out var reason))
                    continue;

                errors++;
                if (errors <= maxList)
                    sb.AppendLine($"({x},{y})↔({nx},{ny}): {reason}");
            }
        }

        if (errors == 0)
            return $"OK — no adjacency violations on {grid.width}×{grid.height} lots.";

        var header = $"{errors} adjacency issue(s) (showing up to {maxList}):\r\n";
        return header + sb;
    }

    static (int kind, int subtype, int grade, int hier, int zone) Sample(
        MetroSaveGrid grid,
        int[] lotKind,
        int[] roadSubtype,
        int[] wayGrade,
        int[] zone,
        int idx,
        int x,
        int y)
    {
        var kind = idx < lotKind.Length ? lotKind[idx] : InferKind(grid.type![idx]);
        var subtype = idx < roadSubtype.Length ? roadSubtype[idx] : 0;
        var grade = idx < wayGrade.Length ? wayGrade[idx] : 0;
        var z = idx < zone.Length ? zone[idx] : 7; // ZoneType.None
        if (kind == 0 && (grid.type![idx] == 1 || grid.type[idx] == 32))
            kind = 1;
        if (kind == 0 && grid.type![idx] == 31)
            kind = 2;
        // Treat zoned empty lots as zone kind when lotKind unset.
        if (kind == 0 && z is not (7 or 5 or 8) && grid.type![idx] == 0)
            kind = 0;
        return (kind, subtype, grade, Hierarchy(subtype), z);
    }

    static int InferKind(int cellType) => cellType switch
    {
        31 => 2,
        1 or 32 => 1,
        _ => 0
    };

    static int Hierarchy(int subtype) => subtype switch
    {
        >= 30 => 3, // highway
        >= 20 => 2, // arterial
        >= 10 => 1, // collector
        _ => 0
    };

    static bool IsRamp(int subtype) => subtype is 31 or 32;

    static bool IsAllowed(
        (int kind, int subtype, int grade, int hier, int zone) a,
        (int kind, int subtype, int grade, int hier, int zone) b,
        out string reason)
    {
        reason = "";
        if (a.kind == 0 && b.kind == 0) return true;

        if (a.kind == 2 || b.kind == 2)
        {
            var road = a.kind == 1 ? a : b.kind == 1 ? b : default;
            if (road.kind != 1) return true;
            if (road.hier == 3 && road.grade == 0)
            {
                reason = "Highway at grade cannot touch river.";
                return false;
            }

            if (road.hier <= 1 && road.grade == 0)
            {
                reason = "Local/collector must meet river via bridge/ramp.";
                return false;
            }

            return true;
        }

        if (a.kind == 1 && b.kind == 0)
            return RoadAllowsZone(a, b.zone, out reason);
        if (a.kind == 0 && b.kind == 1)
            return RoadAllowsZone(b, a.zone, out reason);

        if (a.kind == 1 && b.kind == 1)
        {
            if (a.hier == 3 && b.hier < 3 && !IsRamp(a.subtype) && !IsRamp(b.subtype))
            {
                reason = "Highway needs on/off ramp to meet lower road.";
                return false;
            }

            if (b.hier == 3 && a.hier < 3 && !IsRamp(a.subtype) && !IsRamp(b.subtype))
            {
                reason = "Highway needs on/off ramp to meet lower road.";
                return false;
            }

            var step = Math.Abs(a.hier - b.hier);
            if (step > 1 && !IsRamp(a.subtype) && !IsRamp(b.subtype) && a.grade == 0 && b.grade == 0)
            {
                reason = "Hierarchy jump too large without ramp.";
                return false;
            }

            // Local never junctions at-grade into highway (extra explicit).
            if (a.hier == 0 && b.hier == 3 && a.grade == 0 && b.grade == 0 && !IsRamp(a.subtype) && !IsRamp(b.subtype))
            {
                reason = "Local cannot meet highway at grade.";
                return false;
            }

            if (b.hier == 0 && a.hier == 3 && a.grade == 0 && b.grade == 0 && !IsRamp(a.subtype) && !IsRamp(b.subtype))
            {
                reason = "Local cannot meet highway at grade.";
                return false;
            }
        }

        return true;
    }

    static bool RoadAllowsZone(
        (int kind, int subtype, int grade, int hier, int zone) road,
        int zoneType,
        out string reason)
    {
        reason = "";
        if (road.grade != 0)
        {
            reason = "Non-ground road cannot adjoin zoning.";
            return false;
        }

        if (road.hier >= 2)
        {
            reason = "Arterial/highway cannot adjoin zoning.";
            return false;
        }

        // ZoneType: Residential=0 Commercial=1 Industrial=2 Mixed=3 Office=4 Civic=5 None=7 Green=8
        if (zoneType is 7 or 5 or 8)
            return true;

        if (!AllowsZoneFrontage(zoneType, road.subtype, road.hier, out reason))
            return false;

        return true;
    }

    static bool AllowsZoneFrontage(int zone, int subtype, int hier, out string reason)
    {
        reason = "";
        // Mirror MetroRoadFrontageRules / WorldLotAdjacency.AllowsZoneFrontage (density=0).
        switch (zone)
        {
            case 2: // Industrial → LocalPaved / LocalPavedMedian only
                if (subtype is not (4 or 5))
                {
                    reason = $"Zone Industrial cannot front subtype {subtype}.";
                    return false;
                }

                return true;
            case 1 or 3: // Commercial / Mixed → local hierarchy
                if (hier != 0)
                {
                    reason = $"Zone Commercial/Mixed cannot front hierarchy {hier}.";
                    return false;
                }

                return true;
            case 4: // Office → local or collector
                if (hier is not (0 or 1))
                {
                    reason = "Zone Office cannot front arterial/highway.";
                    return false;
                }

                return true;
            case 0: // Residential low (density 0) → dirt/alley
                if (subtype is not (1 or 2))
                {
                    reason = $"Zone Residential (low) cannot front subtype {subtype}.";
                    return false;
                }

                return true;
            default:
                if (hier != 0)
                {
                    reason = $"Zone {zone} cannot front hierarchy {hier}.";
                    return false;
                }

                return true;
        }
    }
}
