public class Solution
{
    public int MinimumTeachings(int n, int[][] languages, int[][] friendships)
    {
        var m = languages.Length;
        var result = int.MaxValue;
        var langsAll = Enumerable.Range(1, n);
        var langsKnown = Array.ConvertAll(languages, Enumerable.ToHashSet);
        var langsNeed  = Array.ConvertAll(new int[n], _ => new HashSet<int>());

        foreach (var friendship in friendships)
        {
            var u = friendship[0] - 1;
            var v = friendship[1] - 1;

            if (langsKnown[u].Intersect(langsKnown[v]).Any())
                continue;

            foreach (var lang in langsAll.Except(langsKnown[u]))
                langsNeed[lang - 1].Add(u);

            foreach (var lang in langsAll.Except(langsKnown[v]))
                langsNeed[lang - 1].Add(v);
        }

        for (var i = 0; i < n; i++)
            result = Math.Min(result, langsNeed[i].Count);

        return result;
    }
}