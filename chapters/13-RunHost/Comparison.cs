using System.Net;

static class Comparison
{
    public static async Task CheckOverlap(HttpResponseMessage response,
        string slowId, int limit, CancellationToken token)
    {
        string body = await response.Content.ReadAsStringAsync(token);
        if (limit == 2)
        {
            if (response.StatusCode != HttpStatusCode.OK)
                throw new InvalidOperationException("Expected a second read.");
            CheckRead(body.Split('\n', StringSplitOptions.RemoveEmptyEntries),
                slowId);
            Console.WriteLine("Two slots | second request 200 | 3 events");
        }
        else
        {
            if (response.StatusCode != HttpStatusCode.TooManyRequests ||
                body.Length != 0)
                throw new InvalidOperationException("Expected an empty refusal.");
            Console.WriteLine("One slot | second request 429 | 0 events");
        }
    }

    public static void CheckRead(string[] events, string slowId)
    {
        string id = events.First().Split(' ')[0];
        if (id.Length == 0 || id == slowId || !events.SequenceEqual(
            [$"{id} 1 Reading", $"{id} 2 Found Birch", $"{id} 3 Read complete"]))
            throw new InvalidOperationException("Wrong identity or event order.");
    }
}
