// Local decisions about Cedar. These records cannot authenticate anyone.
internal static class Delegation
{
    private enum Service { Bridge, Directory }
    private enum Actor { A, B, App }
    private enum Right { Invoke, Read, ReadEdit, AppRead }
    private sealed record Grant(Service Target, Actor Subject, Right Right);
    private sealed record Case(Actor User = Actor.A, Service Target = Service.Bridge,
        bool Local = false, bool HostAllowed = true, bool ReadConsent = true,
        bool EditConsent = true);

    // Both users may ask the bridge. Only A may read Cedar through delegation.
    private static bool MayRead(Actor user) => user == Actor.A;

    private sealed class Trial(Case input)
    {
        private int requests, calls, reads;

        private Grant? Request(Actor user, Right right)
        {
            requests++;
            if (right == Right.AppRead)
                return new(Service.Directory, Actor.App, right);

            if (!input.ReadConsent) return null;
            if (right == Right.ReadEdit && !input.EditConsent) return null;
            return new(Service.Directory, user, right);
        }

        private string Directory(Grant grant)
        {
            calls++;
            if (grant.Target != Service.Directory) return "Wrong";
            bool allowed = grant.Right switch
            {
                Right.AppRead => grant.Subject == Actor.App,
                Right.Read or Right.ReadEdit => MayRead(grant.Subject),
                _ => false
            };
            if (!allowed) return "Denied";

            reads++;
            return "Board";
        }

        private string Bridge(string mode, bool revised)
        {
            var inbound = new Grant(input.Target, input.User, Right.Invoke);
            if (inbound.Target != Service.Bridge) return "Wrong";
            if (!input.HostAllowed || inbound.Right != Right.Invoke) return "Denied";
            if (input.Local) return "Status";

            if (mode == "audience" && !revised) return Directory(inbound);
            if (mode == "caller")
            {
                bool saved = MayRead(Actor.A);
                bool allowed = revised ? MayRead(inbound.Subject) : saved;
                if (!allowed) return "Denied";
            }

            var right = (mode, revised) switch
            {
                ("identity", false) => Right.AppRead,
                ("scope", false) => Right.ReadEdit,
                _ => Right.Read
            };
            Grant? grant = Request(inbound.Subject, right);
            if (grant is null && mode == "consent" && !revised)
                grant = Request(inbound.Subject, right);
            return grant is null ? "Consent" : Directory(grant);
        }

        public string Observe(string mode, bool revised)
        {
            string reply = Bridge(mode, revised);
            return $"{reply}/{requests}/{calls}/{reads}";
        }
    }

    public static void Run(string mode)
    {
        Console.WriteLine("Cedar    Result/grant requests/directory calls/reads");
        switch (mode)
        {
            case "audience":
                Header("forward", "exchange");
                Show("local", new(Local: true), "Status/0/0/0", "Status/0/0/0");
                Show("wrong input", new(Target: Service.Directory),
                    "Wrong/0/0/0", "Wrong/0/0/0");
                Show("directory", new(), "Wrong/0/1/0", "Board/1/1/1");
                break;
            case "identity":
                Header("app alone", "delegated");
                Show("host refused", new(HostAllowed: false),
                    "Denied/0/0/0", "Denied/0/0/0");
                Show("user A", new(), "Board/1/1/1", "Board/1/1/1");
                Show("user B", new(Actor.B), "Board/1/1/1", "Denied/1/1/0");
                break;
            case "scope":
                Header("read + edit", "read only");
                Show("A both", new(), "Board/1/1/1", "Board/1/1/1");
                Show("A read only", new(EditConsent: false),
                    "Consent/1/0/0", "Board/1/1/1");
                Show("B both", new(Actor.B), "Denied/1/1/0", "Denied/1/1/0");
                break;
            case "consent":
                Header("retry once", "stop");
                Show("granted", new(), "Board/1/1/1", "Board/1/1/1");
                Show("missing", new(ReadConsent: false, EditConsent: false),
                    "Consent/2/0/0", "Consent/1/0/0");
                break;
            case "caller":
                Header("reuse A check", "check now");
                Show("A then A", new(), "Board/1/1/1", "Board/1/1/1");
                Show("A then B", new(Actor.B), "Denied/1/1/0", "Denied/0/0/0");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(mode));
        }

        static void Header(string left, string right) =>
            Console.WriteLine($"{"Case",-17}{left,-19}{right}");

        void Show(string label, Case input, string expectedLeft, string expectedRight)
        {
            string left = new Trial(input).Observe(mode, false);
            string right = new Trial(input).Observe(mode, true);
            if (left != expectedLeft || right != expectedRight)
                throw new InvalidOperationException($"{mode} {label} {left} {right}");
            Console.WriteLine($"{label,-17}{left,-19}{right}");
        }
    }
}
