public class Solution
{
    public int MaximumSwap(int num)
    {
        var result = num;
        var buf = num.ToString().ToCharArray();

        for (var i = 0; i < buf.Length - 1; i++)
        for (var j = i + 1; j < buf.Length; j++)
        {
            if (buf[j] > buf[i])
            {
                (buf[i], buf[j]) = (buf[j], buf[i]);
                result = Math.Max(result, int.Parse(buf));
                (buf[i], buf[j]) = (buf[j], buf[i]);
            }
        }

        return result;
    }
}