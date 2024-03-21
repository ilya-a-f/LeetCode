public class Solution
{
    public IList<int> MostVisited(int n, int[] rounds)
    {
        var maxVisits = 0;
        var result = new List<int>();
        var visits = new Dictionary<int, int>();

        foreach (var sector in GenerateSectors(n, rounds))
        {
            visits[sector] = visits.GetValueOrDefault(sector) + 1;
            var curVisits = visits[sector];

            if (curVisits == maxVisits)
            {
                result.Add(sector);
            }
            else if (curVisits > maxVisits)
            {
                result.Clear();
                result.Add(sector);
                maxVisits = curVisits;
            }
        }

        return result.Order().ToList();
    }

    public IEnumerable<int> GenerateSectors(int n, int[] rounds)
    {
        var sector = rounds[0];

        for (var r = 1; r < rounds.Length; r++)
        {
            while (sector != rounds[r])
            {
                yield return sector;
                sector = sector % n + 1;
            }
        }

        yield return rounds[^1];
    }
}