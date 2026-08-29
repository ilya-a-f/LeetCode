public class Solution
{
    public int MaxValidSplits(int[] nums)
    {
        var span = nums.AsSpan();
        var result = CountSplits(nums);
        var buffer = new int[nums.Length - 1];

        for (var i = 0; i < nums.Length; i++)
        {
            span[..i].CopyTo(buffer);
            var dest = buffer.AsSpan(i..);
            span[(i + 1)..].CopyTo(dest);
            var count = CountSplits(buffer);
            result = Math.Max(result, count);
        }

        return result;
    }

    int CountSplits(int[] buf)
    {
        var count = 0;
        var right2left = new int[buf.Length];
        var left2right = new int[buf.Length];
        right2left[^1] = buf[^1];
        left2right[0] = buf[0];

        for (var i = buf.Length - 2; i >= 0; i--)
            right2left[i] = GCD(right2left[i + 1], buf[i]);

        for (var i = 1; i < buf.Length; i++)
            left2right[i] = GCD(left2right[i - 1], buf[i]);

        for (var i = 0; i < buf.Length - 1; i++)
        {
            if (left2right[i] == right2left[i + 1])
                count += 1;
        }

        return count;
    }

    int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);

        return a;
    }
}