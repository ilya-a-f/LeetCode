public class Solution
{
    // Memo cache: for a given (value, startFactor) pair, store all factor decompositions of `value`
    // using factors >= startFactor. This avoids recomputing identical subproblems reached
    // via different parent branches (overlapping subproblems can occur, e.g. Decompose(6,5)
    // can be reached both from Decompose(30,2) and Decompose(30,4) when n has rich factor structure).
    private readonly Dictionary<(int value, int factor), List<IList<int>>> _memo = new();

    public IList<IList<int>> GetFactors(int n)
    {
        // Top-level call has no external prefix, so the memoized result IS the final answer directly.
        return Decompose(n, factor: 2);
    }

    private List<IList<int>> Decompose(int value, int factor)
    {
        if (_memo.TryGetValue((value, factor), out var cached))
            return cached; // reuse previously computed decomposition instead of recomputing it

        var combos = new List<IList<int>>();

        for (var f = factor; f * f <= value; f++)
        {
            var (quotient, remainder) = int.DivRem(value, f);
            if (remainder != 0) continue;

            combos.Add(new List<int> { f, quotient }); // base two-factor combination

            // Recursively decompose the quotient (memoized), then prepend current factor `f`
            foreach (var sub in Decompose(quotient, f))
            {
                var combo = new List<int>(sub.Count + 1) { f };
                combo.AddRange(sub);
                combos.Add(combo);
            }
        }

        _memo[(value, factor)] = combos; // cache this subproblem's result for future reuse
        return combos;
    }
}