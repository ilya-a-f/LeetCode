public class Solution
{
    public IList<int> MostVisited(int n, int[] rounds)
    {
        var max = 0;
        var visit = new int[n + 1];
        var result = new List<int>();

        foreach (var sector in GenerateSectors(n, rounds))
        {
            var count = visit[sector] += 1;

            if (count == max)
            {
                result.Add(sector);
            }
            else if (count > max)
            {
                max = count;
                result.Clear();
                result.Add(sector);
            }
        }

        return result.Order().ToList();
    }

    public IEnumerable<int> GenerateSectors(int n, int[] rounds)
    {
        var sector = rounds[0];

        for (var i = 1; i < rounds.Length; i++)
        {
            while (sector != rounds[i])
            {
                yield return sector;
                sector = sector % n + 1;
            }
        }

        yield return rounds[^1];
    }
}