public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        var numDict = new Dictionary<int, int>();
        var mapDict = Enumerable.Range(0, 10).ToDictionary(
                i => (char)(i + '0'),
                i => (char)(mapping[i] + '0'));
                
        var comparer = Comparer<int>.Create((a, b) =>
            Map(a).CompareTo(Map(b)));

        return nums.Order(comparer).ToArray();

        int Map(int num)
        {
            if (numDict.TryGetValue(num, out var mapped))
                return mapped;
            
            var str = num.ToString();
            var seq = str.Select(d => mapDict[d]);
            mapped = int.Parse(string.Concat(seq));
            return numDict[num] = mapped;
        }
    }
}