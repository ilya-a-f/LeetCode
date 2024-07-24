public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums) =>
        nums.OrderBy(num => Map(mapping, num)).ToArray();

    public int Map(int[] mapping, int num)
    {
        Span<char> buf = stackalloc char[10];
        num.TryFormat(buf, out var size);

        foreach (ref var d in buf[..size])
            d = (char)(mapping[d - '0'] + '0');

        return int.Parse(buf);
    }
}