public class Solution
{
    List<int> starts  = new();
    List<int> ends    = new();
    List<int> weights = new();

    public Solution(int n, int[] blacklist)
    {
        Array.Sort(blacklist);

        var sum = 0;
        var start = 0;

        foreach (var end in blacklist.Append(n))
        {
            if (start < end)
            {
                starts.Add(start);
                ends.Add(end);
                weights.Add(sum += end - start);
            }

            start = end + 1;
        }
    }

    public int Pick()
    {
        var random = Random.Shared.Next(weights[^1]);
        var index = weights.BinarySearch(random);
        var upperBound = Math.Abs(index + 1);
        return Random.Shared.Next(starts[upperBound], ends[upperBound]);        
    }
}
