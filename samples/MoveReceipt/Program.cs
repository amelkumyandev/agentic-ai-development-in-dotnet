using System;
using System.Runtime.InteropServices;
if (args is ["compare"]) { Compare(); return; }
Console.WriteLine("Policy check only. Supplied lookup results for M7 (15:00 -> 13:00).");
Check(MoveStatus.Committed, NextStep.ReportMoved);
Check(MoveStatus.SlotTaken, NextStep.RecheckAvailability);
Check(MoveStatus.Unknown, NextStep.PauseForReview);
Check((MoveStatus)999, NextStep.PauseForReview);
Console.WriteLine($"All four checks passed on {RuntimeInformation.FrameworkDescription} ({RuntimeInformation.ProcessArchitecture}).");

static NextStep Decide(MoveStatus status) => status switch
{
    MoveStatus.Committed => NextStep.ReportMoved,
    MoveStatus.SlotTaken => NextStep.RecheckAvailability,
    _ => NextStep.PauseForReview
};

static void Check(MoveStatus status, NextStep expected)
{
    NextStep actual = Decide(status);
    if (actual != expected)
        throw new InvalidOperationException($"{status} produced {actual}, expected {expected}.");

    Console.WriteLine($"{status} -> {actual}");
}

static void Compare()
{
    foreach (MoveStatus supplied in Enum.GetValues<MoveStatus>())
    {
        NextStep assumed = NextStep.ReportMoved;
        NextStep checkedStep = Decide(supplied);
        bool confirmed = supplied == MoveStatus.Committed;
        if ((checkedStep == NextStep.ReportMoved) != confirmed)
            throw new InvalidOperationException("Incorrect claim.");
        Console.WriteLine($"{supplied,-11} assume={assumed} " +
            $"lookup={checkedStep}");
    }
}

enum MoveStatus { Unknown, Committed, SlotTaken }
enum NextStep { PauseForReview, ReportMoved, RecheckAvailability }
