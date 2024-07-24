public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums) =>
        nums.OrderBy(num => Map(mapping, num)).ToArray();

    public int Map(int[] mapping, int num)
    {
        var buf = num.ToString().ToCharArray();

        foreach (ref var d in buf.AsSpan())
            d = (char)(mapping[d - '0'] + '0');

        return int.Parse(buf);
    }
}