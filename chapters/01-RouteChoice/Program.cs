using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string mode = args.Length == 0 ? "all" : args[0];
if (args.Length > 1 || mode is not
    ("starter" or "rooms" or "routes" or "study" or "compare" or "all"))
{
    Console.Error.WriteLine("Choose starter, rooms, routes, study, compare or all.");
    return 2;
}

if (mode is "starter" or "all") Starter.Run();
if (mode is "rooms" or "all") Examples.Rooms();
if (mode is "routes" or "all") Examples.Routes();
if (mode is "study" or "all") Information.Run();
if (mode is "compare" or "all") Comparison.Run();
return 0;
