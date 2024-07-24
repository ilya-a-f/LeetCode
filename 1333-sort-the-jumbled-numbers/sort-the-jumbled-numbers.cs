public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums) => nums
        .OrderBy(num => Map(mapping, num))
        .ToArray();

    int Map(int[] mapping, int num) => int.Parse(
        string.Concat(num.ToString().Select(d =>
            (char)(mapping[d - '0'] + '0'))));
}