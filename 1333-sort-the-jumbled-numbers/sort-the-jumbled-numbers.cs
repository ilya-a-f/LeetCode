public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums) =>
        [..nums.OrderBy(num => Map(mapping, num))];

    int Map(int[] mapping, int num)
    {
        var buf = num.ToString().ToCharArray();
        var res = Array.ConvertAll(buf, d => (char)(mapping[d - '0'] + '0'));
        return int.Parse(res);
    }
}