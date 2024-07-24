public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        var dict = nums.ToHashSet().ToDictionary(num => num, Map);
        var comparer = Comparer<int>.Create((a, b) => dict[a] - dict[b]);
        return nums.Order(comparer).ToArray();

        int Map(int num) => int.Parse(
            string.Concat(num.ToString().Select(d =>
                (char)(mapping[d - '0'] + '0'))));
    }
}