public class Solution
{
    public int MinSwaps(int[] data)
    {
        var max = 0;
        var cur = 0;
        var len = data.Sum();

        for (var i = 0; i < data.Length; i++)
        {
            cur += data[i];

            if (i - len >= 0)
                cur -= data[i - len];

            if (i - len + 1 >= 0)
                max = Math.Max(max, cur);
        }

        return len - max;
    }
}