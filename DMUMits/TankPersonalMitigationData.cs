using System;
using System.Collections.Generic;

namespace DMUMits;

public sealed record TankPersonalCall(string First, string Second);

public static partial class TankPersonalMitigationData
{
    private static readonly IReadOnlyDictionary<uint, int> IkuyaPriority = new Dictionary<uint, int>
    {
        [21] = 0, // WAR
        [32] = 1, // DRK
        [37] = 2, // GNB
        [19] = 3, // PLD
    };

    private static readonly IReadOnlyDictionary<string, uint> IkuyaPlusCentreChaosJob =
        new Dictionary<string, uint>
        {
            ["19-21"] = 21, // WAR/PLD
            ["19-32"] = 19, // PLD/DRK
            ["19-37"] = 37, // PLD/GNB
            ["21-32"] = 21, // WAR/DRK
            ["21-37"] = 21, // WAR/GNB
            ["32-37"] = 37, // GNB/DRK
        };

    public static string GetPairKey(uint firstJob, uint secondJob)
    {
        return firstJob > 0 && secondJob > 0 && firstJob != secondJob
            ? $"{Math.Min(firstJob, secondJob)}-{Math.Max(firstJob, secondJob)}"
            : string.Empty;
    }

    public static string GetPlanNotes(
        DmuMitigationSheet sheet,
        DmuPhase phase,
        uint localJob,
        uint otherJob,
        IkuyaPlusP3Plan plusP3Plan)
    {
        if (sheet == DmuMitigationSheet.IkuyaMitty)
        {
            return IkuyaTankNotes.TryGetValue(phase, out var note) ? note : string.Empty;
        }

        if (sheet != DmuMitigationSheet.IkuyaPlus)
        {
            return string.Empty;
        }

        var pairKey = GetPairKey(localJob, otherJob);
        if (phase == DmuPhase.P3 && plusP3Plan == IkuyaPlusP3Plan.ExdeathWall)
        {
            return pairKey == "19-32" ? IkuyaPlusPldDrkWallNote : string.Empty;
        }

        return IkuyaPlusTankNotes.TryGetValue(pairKey, out var pairNotes) &&
            pairNotes.TryGetValue(phase, out var pairNote)
            ? pairNote
            : string.Empty;
    }

    public static bool IsIkuyaPlusP3PlanAvailable(uint localJob, uint otherJob, TankBossRole localBossRole, IkuyaPlusP3Plan plan)
    {
        var pairKey = GetPairKey(localJob, otherJob);
        if (localBossRole == TankBossRole.Unassigned ||
            !IkuyaPlusCentreChaosJob.TryGetValue(pairKey, out var chaosJob))
        {
            return false;
        }

        // The supplied wall tables for other pairs contain PLD/DRK labels and
        // abilities, so only the PLD/DRK wall table can be used as written.
        if (plan == IkuyaPlusP3Plan.ExdeathWall && pairKey != "19-32")
        {
            return false;
        }

        return (localBossRole == TankBossRole.Chaos && localJob == chaosJob) ||
            (localBossRole == TankBossRole.Exdeath && otherJob == chaosJob);
    }

    public static string GetPersonalText(
        DmuMitigationSheet sheet,
        DmuTimelineEvent entry,
        PartySlot localSlot,
        uint localJob,
        uint otherJob,
        TankBossRole localBossRole,
        IkuyaPlusP3Plan plusP3Plan)
    {
        if (localSlot is not (PartySlot.MT or PartySlot.OT) ||
            localBossRole == TankBossRole.Unassigned ||
            !IkuyaPriority.ContainsKey(localJob) ||
            !IkuyaPriority.ContainsKey(otherJob))
        {
            return string.Empty;
        }

        var text = sheet switch
        {
            DmuMitigationSheet.IkuyaMitty => GetIkuyaText(entry, localSlot, localJob, otherJob, localBossRole),
            DmuMitigationSheet.IkuyaPlus => GetIkuyaPlusText(entry, localJob, otherJob, localBossRole, plusP3Plan),
            _ => string.Empty,
        };
        return MitigationTextResolver.ResolveForJob(text, localJob);
    }

    private static string GetIkuyaText(
        DmuTimelineEvent entry,
        PartySlot localSlot,
        uint localJob,
        uint otherJob,
        TankBossRole localBossRole)
    {
        if (!IkuyaCalls.TryGetValue(entry.Id, out var call))
        {
            return string.Empty;
        }

        var useFirst = entry.Phase switch
        {
            DmuPhase.P1 or DmuPhase.P2 or DmuPhase.P4 => localSlot == PartySlot.MT,
            DmuPhase.P3 => localBossRole == TankBossRole.Chaos,
            DmuPhase.P5 => IkuyaPriority[localJob] < IkuyaPriority[otherJob],
            _ => false,
        };
        return useFirst ? call.First : call.Second;
    }

    private static string GetIkuyaPlusText(
        DmuTimelineEvent entry,
        uint localJob,
        uint otherJob,
        TankBossRole localBossRole,
        IkuyaPlusP3Plan plusP3Plan)
    {
        var pairKey = GetPairKey(localJob, otherJob);
        if (!IkuyaPlusPairCalls.TryGetValue(pairKey, out var pairCalls))
        {
            return string.Empty;
        }

        if (entry.Phase == DmuPhase.P3)
        {
            if (!IsIkuyaPlusP3PlanAvailable(localJob, otherJob, localBossRole, plusP3Plan))
            {
                return string.Empty;
            }

            if (plusP3Plan == IkuyaPlusP3Plan.ExdeathWall)
            {
                return IkuyaPlusPldDrkWallCalls.TryGetValue(entry.Id, out var wallCalls) &&
                    wallCalls.TryGetValue(localJob, out var wallText)
                    ? wallText
                    : string.Empty;
            }
        }

        return pairCalls.TryGetValue(entry.Id, out var calls) &&
            calls.TryGetValue(localJob, out var text)
            ? text
            : string.Empty;
    }
}
