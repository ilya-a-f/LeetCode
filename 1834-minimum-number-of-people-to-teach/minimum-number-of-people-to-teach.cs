public class Solution
{
    public int MinimumTeachings(int n, int[][] languages, int[][] friendships)
    {
        var peopleToTeach = new HashSet<int>();

        foreach (var language in languages)
            Array.Sort(language);

        foreach (var friendship in friendships)
        {
            var u = friendship[0];
            var v = friendship[1];

            if (!BothKnowCommonLanguage(u, v))
            {
                peopleToTeach.Add(u);
                peopleToTeach.Add(v);
            }
        }

        var knownLanguages = new int[n];

        foreach (var person in peopleToTeach)
        foreach (var lang in languages[person - 1])
            knownLanguages[lang - 1] += 1;

        return peopleToTeach.Count - knownLanguages.Max();

        bool BothKnowCommonLanguage(int u, int v)
        {
            var (i1, i2) = (0, 0);
            var arr1 = languages[u - 1];
            var arr2 = languages[v - 1];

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