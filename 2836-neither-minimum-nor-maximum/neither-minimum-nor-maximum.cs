public class Solution
{
    public int FindNonMinOrMax(int[] nums)
    {
        if (nums.Length < 3)
            return -1;

        Span<int> buf = stackalloc int[3];
        nums.AsSpan(0, 3).CopyTo(buf);
        buf.Sort();
        return buf[1];
    }
}