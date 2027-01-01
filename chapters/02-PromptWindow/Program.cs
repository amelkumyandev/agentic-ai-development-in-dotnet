using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string mode = args.Length == 0 ? "all" : args[0];
if (args.Length > 1 || mode is not ("all" or "starter" or "tokens"
    or "sample" or "compare" or "cache" or "paths" or "bounds"))
{
    Console.Error.WriteLine(
        "Choose starter, tokens, sample, compare, cache, paths, bounds or all.");
    return 2;
}

if (mode is "starter" or "all") Prompt.Run();
if (mode is "tokens" or "all") Tokens.Run();
if (mode is "sample" or "all") Sampling.Run();
if (mode is "compare" or "all") Comparison.Run();
if (mode is "cache" or "all") Decoder.Run();
if (mode is "paths" or "all") Paths.Run();
if (mode is "bounds" or "all") Boundaries.Run();
return 0;
