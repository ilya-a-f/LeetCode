public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        var chrDict = Enumerable.Range(0, 10).ToDictionary(
            i => (char)(i + '0'),
            i => (char)(mapping[i] + '0'));

        var numDict = nums.ToHashSet().ToDictionary(
            num => num,
            num => int.Parse(string.Concat(num.ToString().Select(d => chrDict[d]))));

        var comparer = Comparer<int>.Create((a, b) => numDict[a].CompareTo(numDict[b]));

        return nums.Order(comparer).ToArray();
    }
}