public class Solution
{
    public int MinimumTeachings(int n, int[][] languages, int[][] friendships)
    {
        var result = int.MaxValue;
        var peopleToTeach = new HashSet<int>();

        foreach (var language in languages)
            Array.Sort(language);

        var langsNeed = Array.ConvertAll(new int[n], _ => new HashSet<int>());

        foreach (var friendship in friendships)
        {
            var u = friendship[0] - 1;
            var v = friendship[1] - 1;

            if (BothKnowCommonLanguage(u, v))
                continue;

            peopleToTeach.Add(u);
            peopleToTeach.Add(v);

            foreach (var lang in languages[u])
                langsNeed[lang - 1].Add(u);

            foreach (var lang in languages[v])
                langsNeed[lang - 1].Add(v);
        }

        for (var i = 0; i < n; i++)
            result = Math.Min(result, peopleToTeach.Count - langsNeed[i].Count);

        return result;

        bool BothKnowCommonLanguage(int u, int v)
        {
            var arr1 = languages[u];
            var arr2 = languages[v];
            var (i1, i2) = (0, 0);

            while (i1 < arr1.Length && i2 < arr2.Length)
            {
                if (arr1[i1] == arr2[i2])
                    return true;

                if (arr1[i1] < arr2[i2])
                    i1 += 1;
                else
                    i2 += 1;
            }

            return false;
        }
    }
}