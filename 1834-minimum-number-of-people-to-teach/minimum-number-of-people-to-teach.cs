public class Solution
{
    public int MinimumTeachings(int n, int[][] languages, int[][] friendships)
    {
        var result = int.MaxValue;
        var peopleToTeach = new HashSet<int>();
        var langsKnown = Array.ConvertAll(languages, Enumerable.ToHashSet);
        var langsNeed = Array.ConvertAll(new int[n], _ => new HashSet<int>());

        foreach (var friendship in friendships)
        {
            var u = friendship[0] - 1;
            var v = friendship[1] - 1;

            if (langsKnown[u].Intersect(langsKnown[v]).Any())
                continue;

            peopleToTeach.Add(u);
            peopleToTeach.Add(v);

            foreach (var lang in langsKnown[u])
                langsNeed[lang - 1].Add(u);

            foreach (var lang in langsKnown[v])
                langsNeed[lang - 1].Add(v);
        }

        for (var i = 0; i < n; i++)
            result = Math.Min(result, peopleToTeach.Count - langsNeed[i].Count);

        return result;
    }
}