// Exhaust the eight-event histories in the final design lab. No calendar is contacted.
internal static class Finish
{
    public static void Run()
    {
        int finalState = 0, permitted = 0, oneLate = 0;
        int[] position = new int[8];
        Visit(0, 0);
        Console.WriteLine($"Final bookings alone | accepted {finalState}");
        Console.WriteLine($"Also check order | accepted {permitted}");
        Console.WriteLine($"Exactly one late receipt among legal histories | {oneLate}");
        if ((finalState, permitted, oneLate) != (5040, 192, 70))
            throw new InvalidOperationException("Release history counts changed.");

        bool Before(char x, char y) => position[x - 'A'] < position[y - 'A'];

        void Visit(int depth, int used)
        {
            if (depth < position.Length)
            {
                for (int i = 0; i < position.Length; i++)
                {
                    int bit = 1 << i;
                    if ((used & bit) != 0) continue;
                    position[i] = depth;
                    Visit(depth + 1, used | bit);
                }
                return;
            }

            // The service records a receipt only after its write. Snapshot precedes freeze.
            if (!Before('B', 'C') || !Before('E', 'F') || !Before('G', 'H')) return;
            finalState++;
            if (!Before('A', 'B') || !Before('D', 'E')) return;
            if (!Before('A', 'G') || !Before('D', 'G')) return;
            if (!Before('B', 'H') || !Before('E', 'H')) return;
            permitted++;
            if (Before('H', 'C') != Before('H', 'F')) oneLate++;
        }
    }
}
