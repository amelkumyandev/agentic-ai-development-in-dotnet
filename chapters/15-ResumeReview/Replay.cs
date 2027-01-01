using System.Text.Json;
using DurableTask.Core;
using DurableTask.Core.Command;
using DurableTask.Core.Exceptions;
using DurableTask.Core.History;

static class Replay
{
    static readonly DateTime Start = new(2026, 9, 10, 12, 0, 0,
        DateTimeKind.Utc);
    static readonly DateTime Limit = Start.AddMinutes(10);
    static bool Open(DateTime time) => time < Limit;

    sealed class Choice(DateTime wall, bool recorded)
        : TaskOrchestration<string, string>
    {
        public override Task<string> RunTask(
            OrchestrationContext context, string id)
        {
            var now = recorded ? context.CurrentUtcDateTime : wall;
            string task = Open(now) ? "Inspect" : "Escalate";
            return context.ScheduleTask<string>(task, "", id);
        }
    }

    static OrchestratorAction[] Step(OrchestrationRuntimeState state,
        TaskOrchestration program)
    {
        var engine = new TaskOrchestrationExecutor(state, program,
            BehaviorOnContinueAsNew.Carryover,
            ErrorPropagationMode.UseFailureDetails);
        return engine.Execute().Actions.ToArray();
    }

    static HistoryEvent[] Begin() =>
    [
        new OrchestratorStartedEvent(-1) { Timestamp = Start },
        new ExecutionStartedEvent(-1, "\"M7\"")
        {
            Name = "Check", Timestamp = Start,
            OrchestrationInstance = new() { InstanceId = "D1" }
        }
    ];

    static OrchestrationRuntimeState Record(TaskOrchestration program,
        string name, Func<string> work, DateTime resume)
    {
        var first = new OrchestrationRuntimeState();
        foreach (var item in Begin()) first.AddEvent(item);
        if (Step(first, program).Single()
            is not ScheduleTaskOrchestratorAction job || job.Id != 0
            || job.Name != name || job.Input != "[\"M7\"]")
            throw new InvalidOperationException("Unexpected first task.");

        var sent = new TaskScheduledEvent(0, name, job.Version, job.Input);
        sent.Timestamp = Start;
        var past = new OrchestrationRuntimeState([
            .. Begin(), sent,
            new OrchestratorCompletedEvent(-1) { Timestamp = Start }
        ]);
        var result = JsonSerializer.Serialize(work());
        past.AddEvent(new OrchestratorStartedEvent(-1)
            { Timestamp = resume });
        past.AddEvent(new TaskCompletedEvent(-1, 0, result)
            { Timestamp = resume });
        return past;
    }

    static string Decide(DateTime wall, bool recorded)
    {
        var past = Record(new Choice(Start, recorded), "Inspect",
            () => "Birch", wall);
        var actions = Step(past, new Choice(wall, recorded));
        var end = actions.OfType<OrchestrationCompleteOrchestratorAction>()
            .Single();
        if (actions.OfType<ScheduleTaskOrchestratorAction>()
            .SingleOrDefault()?.Name == "Escalate" &&
            end.OrchestrationStatus == OrchestrationStatus.Failed &&
            end.FailureDetails?.ErrorType ==
            typeof(NonDeterministicOrchestrationException).FullName)
            return "Mismatch";
        return Answer(actions);
    }

    static string Answer(OrchestratorAction[] actions)
    {
        if (actions.Single() is OrchestrationCompleteOrchestratorAction end
            && end.OrchestrationStatus == OrchestrationStatus.Completed
            && end.Result is string json
            && JsonSerializer.Deserialize<string>(json) is string s)
            return s;
        throw new InvalidOperationException("Expected completion.");
    }

    public static void Clock()
    {
        var before = Limit.AddTicks(-1);
        string wall = Decide(Limit, false), log = Decide(Limit, true);
        if (!Open(before) || Open(Limit)
            || Decide(before, false) != "Birch"
            || Decide(before, true) != "Birch"
            || wall != "Mismatch" || log != "Birch")
            throw new InvalidOperationException("Wrong replay branch.");

        Console.WriteLine("Durable Task | M7 decision at 12:00 UTC");
        Console.WriteLine($"clock | wall {wall} | recorded {log}");
        Console.WriteLine("Before 12:10 | both replay Inspect and return Birch");
        Console.WriteLine("At 12:10 | wall picks Escalate | history says Inspect");
        Console.WriteLine("New move at 12:10 | approval expired");
    }

    sealed class Directory
    {
        public string Room = "Cedar";
        public int Reads;
        public string Read()
        {
            Reads++;
            return Room;
        }
    }

    sealed class Observe(Directory source, bool activity)
        : TaskOrchestration<string, string>
    {
        public override async Task<string> RunTask(
            OrchestrationContext context, string id)
        {
            if (activity)
                return await context.ScheduleTask<string>("Read", "", id);
            string room = source.Read();
            await context.ScheduleTask<string>("Pause", "", id);
            return room;
        }
    }

    static (string Room, int Reads) Snapshot(bool activity, string next)
    {
        var source = new Directory();
        var past = Record(new Observe(source, activity),
            activity ? "Read" : "Pause",
            activity ? source.Read : () => "OK", Limit);
        if (source.Reads != 1)
            throw new InvalidOperationException("Expected one read.");
        source.Room = next;
        var result = Step(past, new Observe(source, activity));
        return (Answer(result), source.Reads);
    }

    public static void Activity()
    {
        var direct = Snapshot(false, "Birch");
        var saved = Snapshot(true, "Birch");
        if (direct != ("Birch", 2) || saved != ("Cedar", 1)
            || Snapshot(false, "Cedar") != ("Cedar", 2)
            || Snapshot(true, "Cedar") != ("Cedar", 1))
            throw new InvalidOperationException("Wrong original room.");

        Console.WriteLine("Durable Task | Which room did D1 start in?");
        Console.WriteLine($"activity | direct {direct.Room} | saved {saved.Room}");
        Console.WriteLine($"Reads including replay | {direct.Reads} vs {saved.Reads}");
        Console.WriteLine("No change | both report Cedar");
        Console.WriteLine("After M7 | current Birch v8 | original Cedar v7");
    }
}
