public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        return nums.OrderBy(Map).ToArray();

        int Map(int num)
        {
            var size = num == 0 ? 1 : (int)Math.Log10(num) + 1;
            Span<char> buf = stackalloc char[size];
            num.TryFormat(buf, out _);

            foreach (ref var d in buf)
                d = (char)(mapping[d - '0'] + '0');

            return int.Parse(buf);
        }
    }
}