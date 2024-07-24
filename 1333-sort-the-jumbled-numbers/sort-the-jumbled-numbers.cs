public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums) =>
        nums.OrderBy(num => Map(mapping, num)).ToArray();

    private int Map(int[] mapping, int num)
    {
        Span<char> buf = stackalloc char[10];
        num.TryFormat(buf, out var size);
        buf = buf[..size];

        foreach (ref var d in buf)
            d = (char)(mapping[d - '0'] + '0');

        return int.Parse(buf);
    }
}