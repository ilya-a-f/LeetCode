public class Solution
{
    public int MinimumTeachings(int n, int[][] languages, int[][] friendships)
    {
        var knownLanguages = new int[n];
        var peopleToTeach = new HashSet<int>();
        var bitmasks = Array.ConvertAll(languages, Bitmask512.Create);

        foreach (var friendship in friendships)
        {
            var u = friendship[0];
            var v = friendship[1];
            var maskU = bitmasks[u - 1];
            var maskV = bitmasks[v - 1];

            if ((maskU & maskV).PopCount() == 0)
            {
                peopleToTeach.Add(u);
                peopleToTeach.Add(v);
            }
        }

        foreach (var person in peopleToTeach)
        foreach (var lang in languages[person - 1])
            knownLanguages[lang - 1] += 1;

        return peopleToTeach.Count - knownLanguages.Max();
    }
}

public readonly record struct Bitmask512(Int128 W0, Int128 W1, Int128 W2, Int128 W3)
{
    public static Bitmask512 Create(int[] values)
    {
        var w0 = Int128.Zero;
        var w1 = Int128.Zero;
        var w2 = Int128.Zero;
        var w3 = Int128.Zero;

        foreach (var value in values)
        {
            var (div, rem) = int.DivRem(value, 128);

            switch (div)
            {
                case 0: w0 |= Int128.One << rem; break;
                case 1: w1 |= Int128.One << rem; break;
                case 2: w2 |= Int128.One << rem; break;
                case 3: w3 |= Int128.One << rem; break;
                default: throw new ArgumentOutOfRangeException($"{value}");
            }
        }

        return new Bitmask512(w0, w1, w2, w3);
    }

    public static Bitmask512 operator & (Bitmask512 left, Bitmask512 right) =>
        new Bitmask512(
            left.W0 & right.W0, left.W1 & right.W1,
            left.W2 & right.W2, left.W3 & right.W3);

    public int PopCount() =>
        (int)Int128.PopCount(W0) + (int)Int128.PopCount(W1) +
        (int)Int128.PopCount(W2) + (int)Int128.PopCount(W3);
}