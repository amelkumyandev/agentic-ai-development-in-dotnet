static class Comparison
{
    public static void Run(Move approved)
    {
        foreach (bool retain in new[] { false, true })
        {
            var service = new BookingService(retain);
            var host = new Host(service);
            var first = host.Send(approved, Fault.AfterCommit);
            var lookup = host.Reconcile(approved);

            // This diagnostic replay uses the same approved command.
            var replay = host.Send(approved, Fault.None);
            var expected = new Meeting(approved.MeetingId,
                approved.Version + 1, approved.Room, approved.Start);
            if (first != Status.Unknown ||
                lookup != (retain ? Status.Committed : Status.Unknown) ||
                replay != (retain ? Status.Committed : Status.Stale) ||
                service.Current != expected || service.Writes != 1 ||
                service.Receipts != (retain ? 1 : 0))
                throw new InvalidOperationException("Unexpected replay.");

            Console.WriteLine($"Receipts={service.Receipts} | first {first}" +
                $" | lookup {lookup} | replay {replay}" +
                $" | {service.Current.Room} v{service.Current.Version}" +
                $" | writes={service.Writes}");
        }
    }
}
